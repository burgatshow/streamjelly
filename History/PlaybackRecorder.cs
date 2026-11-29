using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.MediaEncoding;
using MediaBrowser.Controller.Session;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Session;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.StreamJelly.History;

/// <summary>
/// Follows the server's playback events and writes one <see cref="HistoryRecord"/> per playback when it stops.
/// While a playback runs, the record collects the most demanding delivery, the transcode reasons, the output
/// format, the time actually played and the data sent.
/// </summary>
public sealed class PlaybackRecorder : IHostedService, IDisposable
{
    /// <summary>Progress reports further apart than this are not counted as played time (seek, sleep, lost reports).</summary>
    private static readonly TimeSpan MaxGap = TimeSpan.FromSeconds(60);

    /// <summary>A playback without reports for this long is closed (its stop event was missed).</summary>
    private static readonly TimeSpan Abandoned = TimeSpan.FromMinutes(10);

    private readonly ISessionManager _sessionManager;
    private readonly IMediaSourceManager _mediaSourceManager;
    private readonly ITranscodeManager _transcodeManager;
    private readonly HistoryStore _store;
    private readonly ILogger<PlaybackRecorder> _logger;
    private readonly object _lock = new();
    private readonly Dictionary<string, Open> _open = new();
    private Timer? _timer;

    public PlaybackRecorder(
        ISessionManager sessionManager,
        IMediaSourceManager mediaSourceManager,
        ITranscodeManager transcodeManager,
        HistoryStore store,
        ILogger<PlaybackRecorder> logger)
    {
        _sessionManager = sessionManager;
        _mediaSourceManager = mediaSourceManager;
        _transcodeManager = transcodeManager;
        _store = store;
        _logger = logger;
    }

    private static bool Enabled => Plugin.Instance?.Configuration.EnableHistory ?? true;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _sessionManager.PlaybackStart += OnProgress;
        _sessionManager.PlaybackProgress += OnProgress;
        _sessionManager.PlaybackStopped += OnStopped;
        _timer = new Timer(_ => CloseAbandoned(), null, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));
        _store.Prune();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _sessionManager.PlaybackStart -= OnProgress;
        _sessionManager.PlaybackProgress -= OnProgress;
        _sessionManager.PlaybackStopped -= OnStopped;
        _timer?.Change(Timeout.Infinite, Timeout.Infinite);

        // Server shutdown: keep what is running.
        List<Open> rest;
        lock (_lock)
        {
            rest = _open.Values.ToList();
            _open.Clear();
        }

        foreach (var o in rest)
        {
            Close(o, false);
        }

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }

    private static string Key(PlaybackProgressEventArgs e)
        => (e.Session?.Id ?? e.DeviceId ?? string.Empty) + "|" + (e.Item?.Id.ToString("N") ?? e.MediaSourceId ?? string.Empty);

    private void OnProgress(object? sender, PlaybackProgressEventArgs e)
    {
        if (!Enabled || e.Session is null || e.IsAutomated)
        {
            return;
        }

        try
        {
            Update(e);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "StreamJelly: could not record playback progress");
        }
    }

    private void OnStopped(object? sender, PlaybackStopEventArgs e)
    {
        if (!Enabled || e.Session is null)
        {
            return;
        }

        try
        {
            var open = Update(e);
            lock (_lock)
            {
                _open.Remove(Key(e));
            }

            Close(open, e.PlayedToCompletion);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "StreamJelly: could not record playback stop");
        }
    }

    private Open Update(PlaybackProgressEventArgs e)
    {
        var session = e.Session;
        var now = DateTime.UtcNow;
        var key = Key(e);
        Open? found;
        lock (_lock)
        {
            if (!_open.TryGetValue(key, out found))
            {
                found = new Open { Record = Begin(e) };
                _open[key] = found;
            }
        }

        var open = found;

        lock (open)
        {
            var rec = open.Record;
            open.LastSeen = now;

            // Played time: position advances between two reports, not paused, no big jumps.
            var pos = e.PlaybackPositionTicks;
            if (pos.HasValue && open.LastPosition.HasValue && !e.IsPaused && !open.WasPaused)
            {
                var played = TimeSpan.FromTicks(pos.Value - open.LastPosition.Value);
                var wall = now - open.LastReport;
                if (played > TimeSpan.Zero && played <= MaxGap && played <= wall + TimeSpan.FromSeconds(5))
                {
                    rec.WatchedSeconds += played.TotalSeconds;
                }
            }

            open.LastPosition = pos ?? open.LastPosition;
            open.WasPaused = e.IsPaused;
            open.LastReport = now;

            // The most demanding delivery wins: Transcode > DirectStream > DirectPlay.
            var method = session.PlayState?.PlayMethod;
            if (method.HasValue && Rank(method.Value.ToString()) >= Rank(rec.PlayMethod))
            {
                rec.PlayMethod = method.Value.ToString();
            }

            var ti = session.TranscodingInfo;
            if (ti is not null && method != PlayMethod.DirectPlay)
            {
                rec.OutContainer = ti.Container ?? rec.OutContainer;
                rec.OutVideoCodec = ti.VideoCodec ?? rec.OutVideoCodec;
                rec.OutAudioCodec = ti.AudioCodec ?? rec.OutAudioCodec;
                rec.OutWidth = ti.Width ?? rec.OutWidth;
                rec.OutHeight = ti.Height ?? rec.OutHeight;
                rec.OutBitrate = ti.Bitrate ?? rec.OutBitrate;
                rec.IsVideoDirect = ti.IsVideoDirect;
                rec.IsAudioDirect = ti.IsAudioDirect;
                var hw = ti.HardwareAccelerationType?.ToString();
                if (!string.IsNullOrEmpty(hw) && !string.Equals(hw, "none", StringComparison.OrdinalIgnoreCase))
                {
                    rec.HardwareAcceleration = hw;
                }

                var reasons = ti.TranscodeReasons.ToString();
                if (reasons != "0")
                {
                    foreach (var r in reasons.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    {
                        if (!rec.TranscodeReasons.Contains(r))
                        {
                            rec.TranscodeReasons.Add(r);
                        }
                    }
                }
            }

            // Data sent by the transcode / remux jobs of this device (the largest value seen per job).
            foreach (var job in ActiveJobs().Where(j => string.Equals(j.DeviceId, session.DeviceId, StringComparison.OrdinalIgnoreCase)))
            {
                var id = job.Id ?? job.PlaySessionId ?? string.Empty;
                open.JobBytes[id] = Math.Max(open.JobBytes.TryGetValue(id, out var b) ? b : 0, job.BytesDownloaded);
            }

            if (open.JobBytes.Count > 0)
            {
                rec.BytesSent = open.JobBytes.Values.Sum();
            }
        }

        return open;
    }

    private HistoryRecord Begin(PlaybackProgressEventArgs e)
    {
        var session = e.Session;
        var dto = session.NowPlayingItem ?? e.MediaInfo;
        var rec = new HistoryRecord
        {
            StartUtc = DateTime.UtcNow,
            UserName = session.UserName,
            Client = session.Client ?? e.ClientName,
            ApplicationVersion = session.ApplicationVersion,
            DeviceName = session.DeviceName ?? e.DeviceName,
            RemoteEndPoint = session.RemoteEndPoint
        };

        if (dto is not null)
        {
            rec.ItemId = dto.Id.ToString("N");
            rec.ItemName = dto.Name;
            rec.ItemType = dto.Type.ToString();
            rec.SeriesName = dto.SeriesName;
            rec.SeasonNumber = dto.ParentIndexNumber;
            rec.EpisodeNumber = dto.IndexNumber;
            rec.ProductionYear = dto.ProductionYear;
            rec.RunTimeTicks = dto.RunTimeTicks;
            rec.BackdropItemId = (dto.BackdropImageTags is { Length: > 0 } ? dto.Id : dto.ParentBackdropItemId ?? dto.SeriesId)?.ToString("N");
            rec.PosterItemId = (dto.SeriesId ?? dto.Id).ToString("N");
        }
        else if (e.Item is not null)
        {
            rec.ItemId = e.Item.Id.ToString("N");
            rec.ItemName = e.Item.Name;
            rec.RunTimeTicks = e.Item.RunTimeTicks;
        }

        // The source file: container and the video / audio streams in use.
        try
        {
            if (e.Item is not null)
            {
                var sources = _mediaSourceManager.GetStaticMediaSources(e.Item, false);
                var src = sources.FirstOrDefault(s => string.Equals(s.Id, e.MediaSourceId, StringComparison.OrdinalIgnoreCase)) ?? sources.FirstOrDefault();
                if (src is not null)
                {
                    rec.SourceContainer = src.Container;
                    rec.SourceBitrate = src.Bitrate;
                    var streams = src.MediaStreams ?? Array.Empty<MediaStream>();
                    var v = streams.FirstOrDefault(s => s.Type == MediaStreamType.Video);
                    var audioIndex = session.PlayState?.AudioStreamIndex ?? src.DefaultAudioStreamIndex;
                    var a = streams.FirstOrDefault(s => s.Type == MediaStreamType.Audio && s.Index == audioIndex)
                            ?? streams.FirstOrDefault(s => s.Type == MediaStreamType.Audio);
                    if (v is not null)
                    {
                        rec.SourceVideoCodec = v.Codec;
                        rec.SourceWidth = v.Width;
                        rec.SourceHeight = v.Height;
                        rec.SourceVideoRange = v.VideoRangeType.ToString();
                    }

                    if (a is not null)
                    {
                        rec.SourceAudioCodec = a.Codec;
                        rec.SourceAudioChannels = a.Channels;
                    }

                    var subIndex = session.PlayState?.SubtitleStreamIndex;
                    var sub = subIndex is >= 0 ? streams.FirstOrDefault(s => s.Type == MediaStreamType.Subtitle && s.Index == subIndex) : null;
                    rec.SourceSubtitleCodec = sub?.Codec;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "StreamJelly: could not read the media source for the history");
        }

        return rec;
    }

    private void Close(Open open, bool completed)
    {
        HistoryRecord rec;
        lock (open)
        {
            rec = open.Record;
            rec.EndUtc = open.LastSeen == default ? DateTime.UtcNow : open.LastSeen;
            rec.PlayedToCompletion = completed;
            rec.PlayMethod ??= "Unknown";
        }

        // Very short starts (a trailer click, an immediate stop) are not worth a line.
        if (rec.WatchedSeconds < 10 && (rec.EndUtc - rec.StartUtc).TotalSeconds < 20)
        {
            return;
        }

        _store.Append(rec);
    }

    private void CloseAbandoned()
    {
        var now = DateTime.UtcNow;
        List<Open> stale;
        lock (_lock)
        {
            stale = _open.Where(p => now - p.Value.LastSeen > Abandoned).Select(p => p.Value).ToList();
            foreach (var key in _open.Where(p => now - p.Value.LastSeen > Abandoned).Select(p => p.Key).ToList())
            {
                _open.Remove(key);
            }
        }

        foreach (var o in stale)
        {
            Close(o, false);
        }
    }

    private static int Rank(string? method) => method switch
    {
        "Transcode" => 3,
        "DirectStream" => 2,
        "DirectPlay" => 1,
        _ => 0
    };

    /// <summary>The running transcode jobs; the list is private in TranscodeManager, so it is read via reflection.</summary>
    private List<TranscodingJob> ActiveJobs()
    {
        try
        {
            var field = _transcodeManager.GetType().GetField("_activeTranscodingJobs", BindingFlags.Instance | BindingFlags.NonPublic)
                        ?? _transcodeManager.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
                            .FirstOrDefault(f => typeof(IEnumerable<TranscodingJob>).IsAssignableFrom(f.FieldType));
            if (field?.GetValue(_transcodeManager) is IEnumerable<TranscodingJob> list)
            {
                lock (list)
                {
                    return list.ToList();
                }
            }
        }
        catch (Exception)
        {
            // Without job data the history has no "data sent" values.
        }

        return new List<TranscodingJob>();
    }

    private sealed class Open
    {
        public HistoryRecord Record { get; set; } = new();

        public DateTime LastSeen { get; set; }

        public DateTime LastReport { get; set; } = DateTime.UtcNow;

        public long? LastPosition { get; set; }

        public bool WasPaused { get; set; }

        public Dictionary<string, long> JobBytes { get; } = new();
    }
}

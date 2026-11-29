using System;
using System.Collections.Generic;

namespace Jellyfin.Plugin.StreamJelly.History;

/// <summary>
/// One finished playback: who watched what, on which client, and how the server delivered it.
/// Stored as one JSON line in the history file.
/// </summary>
public class HistoryRecord
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public DateTime StartUtc { get; set; }

    public DateTime EndUtc { get; set; }

    public string? UserName { get; set; }

    public string? Client { get; set; }

    public string? ApplicationVersion { get; set; }

    public string? DeviceName { get; set; }

    public string? RemoteEndPoint { get; set; }

    public string? ItemId { get; set; }

    public string? ItemName { get; set; }

    public string? ItemType { get; set; }

    public string? SeriesName { get; set; }

    public int? SeasonNumber { get; set; }

    public int? EpisodeNumber { get; set; }

    public int? ProductionYear { get; set; }

    public long? RunTimeTicks { get; set; }

    public string? BackdropItemId { get; set; }

    public string? PosterItemId { get; set; }

    /// <summary>Gets or sets the most demanding delivery seen: DirectPlay, DirectStream or Transcode.</summary>
    public string? PlayMethod { get; set; }

    public string? SourceContainer { get; set; }

    public string? SourceVideoCodec { get; set; }

    public int? SourceWidth { get; set; }

    public int? SourceHeight { get; set; }

    public string? SourceVideoRange { get; set; }

    public string? SourceAudioCodec { get; set; }

    public int? SourceAudioChannels { get; set; }

    public string? SourceSubtitleCodec { get; set; }

    public int? SourceBitrate { get; set; }

    public string? OutContainer { get; set; }

    public string? OutVideoCodec { get; set; }

    public string? OutAudioCodec { get; set; }

    public int? OutWidth { get; set; }

    public int? OutHeight { get; set; }

    public int? OutBitrate { get; set; }

    public bool? IsVideoDirect { get; set; }

    public bool? IsAudioDirect { get; set; }

    public string? HardwareAcceleration { get; set; }

    public List<string> TranscodeReasons { get; set; } = new();

    /// <summary>Gets or sets the time actually played (pauses and seeks excluded), in seconds.</summary>
    public double WatchedSeconds { get; set; }

    /// <summary>Gets or sets the data the client downloaded from transcode / remux jobs (null for direct play).</summary>
    public long? BytesSent { get; set; }

    public bool PlayedToCompletion { get; set; }
}

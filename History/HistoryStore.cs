using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using MediaBrowser.Common.Configuration;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.StreamJelly.History;

/// <summary>
/// The playback history: a JSON-lines file (one record per line) in Jellyfin's data folder,
/// <c>data/streamjelly/history.jsonl</c>. Old records are dropped according to the retention setting.
/// </summary>
public class HistoryStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    private readonly object _lock = new();
    private readonly string _path;
    private readonly ILogger<HistoryStore> _logger;
    private DateTime _lastPrune = DateTime.MinValue;

    public HistoryStore(IApplicationPaths paths, ILogger<HistoryStore> logger)
    {
        _logger = logger;
        var dir = Path.Combine(paths.DataPath, "streamjelly");
        Directory.CreateDirectory(dir);
        _path = Path.Combine(dir, "history.jsonl");
    }

    /// <summary>Gets the retention in days from the settings; 0 keeps everything.</summary>
    private static int RetentionDays => Math.Max(0, Plugin.Instance?.Configuration.HistoryDays ?? 90);

    public void Append(HistoryRecord record)
    {
        lock (_lock)
        {
            try
            {
                File.AppendAllText(_path, JsonSerializer.Serialize(record, JsonOptions) + "\n");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "StreamJelly: could not write the playback history");
            }

            if (DateTime.UtcNow - _lastPrune > TimeSpan.FromHours(6))
            {
                PruneLocked();
            }
        }
    }

    /// <summary>Gets the records that ended within the last <paramref name="days"/> days (0: all), newest first.</summary>
    public List<HistoryRecord> Read(int days)
    {
        var from = days > 0 ? DateTime.UtcNow.AddDays(-days) : DateTime.MinValue;
        lock (_lock)
        {
            return ReadAllLocked().Where(r => r.EndUtc >= from).OrderByDescending(r => r.EndUtc).ToList();
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            try
            {
                File.Delete(_path);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "StreamJelly: could not delete the playback history");
            }
        }
    }

    /// <summary>Drops the records older than the retention.</summary>
    public void Prune()
    {
        lock (_lock)
        {
            PruneLocked();
        }
    }

    private void PruneLocked()
    {
        _lastPrune = DateTime.UtcNow;
        var days = RetentionDays;
        if (days <= 0 || !File.Exists(_path))
        {
            return;
        }

        try
        {
            var from = DateTime.UtcNow.AddDays(-days);
            var all = ReadAllLocked();
            var keep = all.Where(r => r.EndUtc >= from).ToList();
            if (keep.Count == all.Count)
            {
                return;
            }

            var tmp = _path + ".tmp";
            File.WriteAllLines(tmp, keep.Select(r => JsonSerializer.Serialize(r, JsonOptions)));
            File.Move(tmp, _path, true);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "StreamJelly: could not prune the playback history");
        }
    }

    private List<HistoryRecord> ReadAllLocked()
    {
        var list = new List<HistoryRecord>();
        if (!File.Exists(_path))
        {
            return list;
        }

        foreach (var line in File.ReadLines(_path))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            try
            {
                var record = JsonSerializer.Deserialize<HistoryRecord>(line, JsonOptions);
                if (record is not null)
                {
                    list.Add(record);
                }
            }
            catch (JsonException)
            {
                // A damaged line (e.g. power loss while writing) is skipped.
            }
        }

        return list;
    }
}

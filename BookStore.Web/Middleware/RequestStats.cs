using System.Collections.Concurrent;

namespace BookStore.Web.Middleware;

// singleton - bezpieczny wielowątkowo licznik
public class RequestStats
{
    private long _total;
    private readonly ConcurrentDictionary<string, long> _pathCounts = new(StringComparer.OrdinalIgnoreCase);

    // odczyt stanu licznika
    public long Total => Interlocked.Read(ref _total);

    // inkrementacja licznika globalnego oraz licznika dla danej ścieżki
    public long Hit(string path)
    {
        var normalizedPath = string.IsNullOrEmpty(path) ? "/" : path;
        _pathCounts.AddOrUpdate(normalizedPath, 1, (_, count) => count + 1);
        return Interlocked.Increment(ref _total);
    }

    // zwraca N najpopularniejszych ścieżek
    public List<KeyValuePair<string, long>> GetTopPaths(int count = 5) =>
        _pathCounts
            .OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key)
            .Take(count)
            .ToList();
}

using System.Collections.Concurrent;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class CacheService<TValue>(TimeSpan? lifetime = null)
{
    private readonly ConcurrentDictionary<string, (TValue Value, DateTimeOffset Expires)> _items = new(StringComparer.OrdinalIgnoreCase);
    private readonly TimeSpan _lifetime = lifetime ?? TimeSpan.FromMinutes(10);
    public bool TryGet(string key, out TValue? value)
    {
        if (_items.TryGetValue(key, out var item) && item.Expires > DateTimeOffset.UtcNow) { value = item.Value; return true; }
        _items.TryRemove(key, out _); value = default; return false;
    }
    public void Set(string key, TValue value) => _items[key] = (value, DateTimeOffset.UtcNow.Add(_lifetime));
    public void Remove(string key) => _items.TryRemove(key, out _);
    public void Clear() => _items.Clear();
}
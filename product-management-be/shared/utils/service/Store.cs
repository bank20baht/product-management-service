using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Caching.Memory;

namespace Shared.Service;

public interface IStore
{
    void SetToken(string key, string token, TimeSpan ttl);
    string? GetToken(string key);
    void RemoveToken(string key);
}
[ExcludeFromCodeCoverage]
public class Store(IMemoryCache cache) : IStore
{
    private readonly IMemoryCache _cache = cache;

    public void SetToken(string key, string token, TimeSpan ttl)
    {
        _cache.Set(key, token, ttl);
    }

    public string? GetToken(string key)
    {
        return _cache.TryGetValue(key, out string? token) ? token : null;
    }

    public void RemoveToken(string key)
    {
        _cache.Remove(key);
    }
}
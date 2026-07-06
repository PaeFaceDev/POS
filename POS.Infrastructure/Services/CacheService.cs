using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace POS.Infrastructure.Services;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default);
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
    Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default);
}

public class CacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache? _distributedCache;
    private readonly bool _useDistributedCache;

    public CacheService(IMemoryCache memoryCache, IDistributedCache? distributedCache = null)
    {
        _memoryCache = memoryCache;
        _distributedCache = distributedCache;
        _useDistributedCache = distributedCache != null;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        if (_useDistributedCache && _distributedCache != null)
        {
            var cachedValue = await _distributedCache.GetStringAsync(key, cancellationToken);
            if (cachedValue != null)
            {
                return JsonSerializer.Deserialize<T>(cachedValue);
            }
            return default;
        }

        return _memoryCache.Get<T>(key);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        if (_useDistributedCache && _distributedCache != null)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(30)
            };
            var serializedValue = JsonSerializer.Serialize(value);
            await _distributedCache.SetStringAsync(key, serializedValue, options, cancellationToken);
        }
        else
        {
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(30)
            };
            _memoryCache.Set(key, value, options);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        if (_useDistributedCache && _distributedCache != null)
        {
            await _distributedCache.RemoveAsync(key, cancellationToken);
        }
        else
        {
            _memoryCache.Remove(key);
        }
    }

    public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        if (_useDistributedCache && _distributedCache != null)
        {
            // For Redis, you would use server-side operations
            // This is a simplified version - in production, use Redis keys command
            // For now, we'll skip this in distributed cache mode
        }
        else
        {
            // For IMemoryCache, we need to track keys or use a different approach
            // This is a limitation of IMemoryCache - it doesn't support prefix-based removal
            // In production, consider using a caching solution that supports this
        }
    }
}

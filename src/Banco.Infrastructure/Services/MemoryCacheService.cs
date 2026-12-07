using Banco.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Banco.Infrastructure.Services;

/// <summary>
/// Cache en memoria sobre IMemoryCache. Copiado del molde (MotorOfertas.Common).
/// </summary>
public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<MemoryCacheService> _logger;

    public MemoryCacheService(IMemoryCache memoryCache, ILogger<MemoryCacheService> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<T?> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan expiration)
    {
        if (_memoryCache.TryGetValue(key, out T? cached))
        {
            _logger.LogInformation("Cache HIT para key: {Key}", key);
            return cached;
        }

        _logger.LogInformation("Cache MISS para key: {Key}. Invocando factory.", key);
        T? result = await factory();

        if (result is not null)
        {
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            };

            _memoryCache.Set(key, result, options);
            _logger.LogInformation("Resultado almacenado en cache para key: {Key}. Expira en: {Expiration}", key, expiration);
        }

        return result;
    }

    public T? Get<T>(string key)
    {
        _memoryCache.TryGetValue(key, out T? value);
        return value;
    }

    public void Remove(string key)
    {
        _memoryCache.Remove(key);
        _logger.LogDebug("Cache eliminado para key: {Key}", key);
    }
}

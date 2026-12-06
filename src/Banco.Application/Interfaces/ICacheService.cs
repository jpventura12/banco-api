namespace Banco.Application.Interfaces;

/// <summary>
/// Cache en memoria. Abstracción copiada del molde (MotorOfertas.Common).
/// Implementación (MemoryCacheService) en Infrastructure.
/// </summary>
public interface ICacheService
{
    Task<T?> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan expiration);
    T? Get<T>(string key);
    void Remove(string key);
}

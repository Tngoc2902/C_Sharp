using System.Text.Json;
using StackExchange.Redis;
using TodoApp.Application.DTOs;

namespace TodoApp.Infrastructure.Caching;
public class RedisTodoCacheService
{
    private readonly IDatabase _redis;

    public RedisTodoCacheService(IConnectionMultiplexer redis)
    {
        _redis = redis.GetDatabase();
    }

    private string CacheKey(Guid userId) => $"todos:{userId}";

    public async Task<List<TodoItemDto>?> GetCachedTodosAsync(Guid userId)
    {
        var value = await _redis.StringGetAsync(CacheKey(userId));
        if (value.IsNullOrEmpty)
            return null;

        return JsonSerializer.Deserialize<List<TodoItemDto>>(value!);
    }

    public async Task SetCachedTodosAsync(Guid userId, List<TodoItemDto> todos)
    {
        var json = JsonSerializer.Serialize(todos);

        await _redis.StringSetAsync(CacheKey(userId), json, TimeSpan.FromMinutes(10));
    }

    public async Task InvalidateCache(Guid userId)
    {
        await _redis.KeyDeleteAsync(CacheKey(userId));
    }
}

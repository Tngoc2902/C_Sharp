
//using Newtonsoft.Json;
//using StackExchange.Redis;
//using WebApplication1.Application.Interfaces;


//namespace WebApplication1.Persistence
//{
//    public class RedisOrderCache(IConnectionMultiplexer redis) : IRedisCacheService
//    {
//        private readonly IDatabase _db = redis.GetDatabase();

//        public async Task SetAsync<T>(string key, T value, TimeSpan? ttl = null)
//        {
//            var json = JsonSerializer.Serialize(value);
//            await _db.StringSetAsync(key, json, ttl);
//        }

//        public async Task<T?> GetAsync<T>(string key)
//        {
//            var value = await _db.StringGetAsync(key);
//            return value.HasValue ? JsonSerializer.Deserialize<T>(value!) : default;
//        }

//        public async Task RemoveAsync(string key)
//        {
//            await _db.KeyDeleteAsync(key);
//        }
//    }

//}

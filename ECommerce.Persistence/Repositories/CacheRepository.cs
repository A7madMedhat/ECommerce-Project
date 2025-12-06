using ECommerce.Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Repositories
{
    public class CacheRepository : ICacheRepository
    {
        private readonly IDatabase database;
        public CacheRepository(IConnectionMultiplexer connection)
        {
            database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string CacheKey)
        {
            var Data = await database.StringGetAsync(CacheKey);
            if (Data.IsNullOrEmpty) return null;
            return Data;
        }

        public async Task SetAsync(string CacheKey, string CacheValue, TimeSpan TimeToLive)
        {
            await database.StringSetAsync(CacheKey, CacheValue, TimeToLive);
        }
    }
}

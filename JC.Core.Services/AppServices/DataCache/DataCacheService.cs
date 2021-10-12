using JC.Core.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System;

namespace JC.Core.Services.AppServices
{
    public class DataCacheService : IDataCacheService
    {
        private readonly IMemoryCache _memoryCache;

        public DataCacheService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public bool AddDataCache(string key, string value, MemoryCacheEntryOptions options)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentNullException(nameof(key));
            }
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException(nameof(value));
            }
            _memoryCache.Set(key, value, options);

            return Exists(key, out object cached);
        }

        public bool Exists(string key, out object cached)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentNullException(nameof(key));
            }
            return _memoryCache.TryGetValue(key, out cached);
        }

        public string GetDataCache(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentNullException(nameof(key));
            }
            var exist = Exists(key, out object cacheValue);
            if (exist)
            {
                return cacheValue.ToString();
            }

            return "";
        }
    }
}

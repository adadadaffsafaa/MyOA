using Microsoft.Extensions.Caching.Memory;

namespace JC.Core.Interfaces
{
    public interface IDataCacheService
    {
        /// <summary>
        /// 添加缓存数据
        /// </summary>
        /// <param name="key">缓存Key</param>
        /// <param name="value">缓存value</param>
        /// <param name="options">MemoryCacheEntryOptions</param>
        /// <returns></returns>
        bool AddDataCache(string key, string value, MemoryCacheEntryOptions options);

        /// <summary>
        /// 验证缓存项是否存在
        /// </summary>
        /// <param name="key">缓存Key</param>
        /// <returns></returns>
        bool Exists(string key, out object cached);

        /// <summary>
        /// 获取缓存数据
        /// </summary>
        /// <param name="key">缓存Key</param>
        /// <returns></returns>
        string GetDataCache(string key);
    }
}

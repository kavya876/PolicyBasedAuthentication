using Interfaces.IManager;
using Microsoft.Extensions.Caching.Memory;

namespace Managers
{
    public class InMemoryStore : IInMemoryStore
    {
        private readonly IMemoryCache _memoryCache;
        public InMemoryStore(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }
        public T? GetT<T>(string key)
        {
            _memoryCache.TryGetValue(key, out T? item);
            return item;
        }

        public void Remove(string key)
        {
            _memoryCache.Remove(key);
        }

        public void Set<T>(string key, T item, TimeSpan? expiration = null)
        {
            if (expiration.HasValue)
            {
                _memoryCache.Set(key, item, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration
                });
            }
            else
            {
                _memoryCache.Set(key, item);
            }
        }

        public bool TryGet<T>(string key, out T? item)
        {
            var found = _memoryCache.TryGetValue(key, out var row);
            if (found && row is T typed)
            {
                item = typed;
                return true;
            }
            item = default;
            return false;
        }
    }
}
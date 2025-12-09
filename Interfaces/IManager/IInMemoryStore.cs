namespace Interfaces.IManager
{
    public interface IInMemoryStore
    {
        // Save any value under a key, optionally with TTL
        void Set<T>(string key, T item, TimeSpan? expiration = null);
        // Get a value back as the type you stored
        T? GetT<T>(string key);
        // TryGet variant so you can short-circuit when present
        bool TryGet<T>(string key, out T? item);
        // Remove a key from the store
        void Remove(string key);
    }
}
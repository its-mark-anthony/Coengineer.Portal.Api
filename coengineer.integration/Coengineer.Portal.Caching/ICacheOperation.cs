namespace Coengineer.Portal.Caching
{
    public interface ICacheOperation
    {
        Task<TData?> GetAsync<TData>(string key) where TData : class;

        Task StoreAsync<TData>(string key, TData value, int? hours = null);

        Task StoreAsync(string key, object obj, int? hours = null);

        Task RemoveAsync(string key);
    }
}
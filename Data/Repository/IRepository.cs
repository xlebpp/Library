using Data.Models;

namespace Data.Repository
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetById(int id, CancellationToken token);
        Task<List<T>> GetAll(CancellationToken token);
        IQueryable<T> GetQuery();
        Task Add(T entity, CancellationToken token);
        void Update(T entity);
        Task Delete (int id, CancellationToken token);
        Task Save(CancellationToken token);
        Task<PagedResult<T>> GetPagedAsync(QueryParams queryParams, CancellationToken token, string[]? includeProperties = null);
    }
}

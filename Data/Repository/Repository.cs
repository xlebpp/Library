using Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Reflection;

namespace Data.Repository
{
    public class Repository<T>: IRepository<T> where T :BaseEntity
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task Add(T entity, CancellationToken token) =>
            await _dbSet.AddAsync(entity, token);
       

        public async Task Delete(int id, CancellationToken token)
        {
            var entity = await GetById(id,token);
            if(entity != null)
            {
                entity.SoftDelete();
                _context.Update(entity);
            }
        }

        public async Task<List<T>> GetAll(CancellationToken token) =>
           await _dbSet.ToListAsync(token);

        public async Task<T?> GetById(int id, CancellationToken token) =>
            await _dbSet.FindAsync([id],token);


        public IQueryable<T> GetQuery()=>
            _dbSet.AsQueryable();
      

        public Task Save(CancellationToken token) =>
            _context.SaveChangesAsync(token);


        public void Update(T entity) =>
            _dbSet.Update(entity);


        public async Task<Models.PagedResult<T>> GetPagedAsync(QueryParams queryParams,CancellationToken token, string[]? includeProperties = null)
        {
            var query = _dbSet.AsQueryable();
            if (includeProperties != null)
            {
                foreach (var includeProperty in includeProperties)
                {
                    query = query.Include(includeProperty);
                }
            }
            var sortDirection = queryParams.SortDirection?.ToLower() == "desc"
                ? "desc"
                : "asc";

            var sortBy = string.IsNullOrWhiteSpace(queryParams.SortBy)
                ? "Id"
                : queryParams.SortBy;

            var propertyInfo = typeof(T).GetProperty(
                sortBy,
                BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

            if (propertyInfo != null)
            {
                string ordering = $"{propertyInfo.Name} {sortDirection}";
                query = query.OrderBy(ordering);
            }
            else
            {
                query = sortDirection == "desc"
                    ? query.OrderByDescending(x => x.Id)
                    : query.OrderBy(x => x.Id);
            }
            var totalCount = await query.CountAsync(token);
            var items = await query
                .Skip(queryParams.Skip)
                .Take(queryParams.Take)
                .ToListAsync(token);
            return new Models.PagedResult<T>
            {
                Items = items,
                TotalCount = totalCount,
                Page = queryParams.Page,
                PageSize = queryParams.PageSize
            };
        }
    }
}

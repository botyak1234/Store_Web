using BookStore.Domain.Common;
using BookStore.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Data;

public class GenericRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly BookStoreDbContext _context;
    protected readonly DbSet<T> _db;

    public GenericRepository(BookStoreDbContext context)
    {
        _context = context;
        _db = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id) => await _db.FindAsync(id);

    public virtual async Task<IEnumerable<T>> GetAllAsync() =>
        await _db.ToListAsync();

    public virtual async Task AddAsync(T entity)
    {
        await _db.AddAsync(entity);
    }

    public virtual void Update(T entity)
    {
        _db.Update(entity);
    }

    public virtual void Delete(T entity)
    {
        _db.Remove(entity);
    }
}

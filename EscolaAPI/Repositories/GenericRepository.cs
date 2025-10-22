using Microsoft.EntityFrameworkCore;
using EscolaAPI.Data;

namespace EscolaAPI.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> _set;

    public GenericRepository(AppDbContext db)
    {
        _db = db;
        _set = _db.Set<T>();
    }

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    public async Task<List<T>> GetAllAsync() => await _set.ToListAsync();
    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
    public void Remove(T entity) => _set.Remove(entity);
    public void Update(T entity) => _set.Update(entity);
    public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
}

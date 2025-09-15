using Microsoft.EntityFrameworkCore;
using VideoGames.Api.Data;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext _db;
    protected readonly DbSet<T> _set;
    public Repository(ApplicationDbContext db) { _db = db; _set = _db.Set<T>(); }

    public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    public void Update(T entity) => _set.Update(entity);
    public void Delete(T entity) => _set.Remove(entity);
    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}

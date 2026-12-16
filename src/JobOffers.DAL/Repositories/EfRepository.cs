using JobOffers.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobOffers.DAL.Repositories;

public class EfRepository<T>(
    JobOffersDbContext context,
    Func<IQueryable<T>, IQueryable<T>>? include = null) : IRepository<T>
    where T : class
{
    private readonly DbSet<T> _dbSet = context.Set<T>();

    private IQueryable<T> Query() => include is null ? _dbSet : include(_dbSet);

    public IReadOnlyList<T> GetAll() => Query().ToList();

    public T? GetById(int id) =>
        Query().FirstOrDefault(e => EF.Property<int>(e, "Id") == id);

    public T Add(T entity)
    {
        _dbSet.Add(entity);
        return entity;
    }

    public void Update(T entity) => _dbSet.Update(entity);

    public bool Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return false;
        }

        _dbSet.Remove(entity);
        return true;
    }
}
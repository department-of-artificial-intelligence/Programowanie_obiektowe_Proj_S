using JobOffers.DAL.Interfaces;

namespace JobOffers.DAL.Repositories;

public class InMemoryRepository<T>(Func<T, int> getId, Action<T, int> setId) : IRepository<T>
    where T : class
{
    private readonly List<T> _items = [];
    private int _nextId = 1;

    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();

    public T? GetById(int id) => _items.FirstOrDefault(item => getId(item) == id);

    public T Add(T entity)
    {
        if (getId(entity) == 0)
        {
            setId(entity, _nextId++);
        }

        _items.Add(entity);
        return entity;
    }

    public void Update(T entity)
    {
        var id = getId(entity);
        var index = _items.FindIndex(item => getId(item) == id);
        if (index >= 0)
        {
            _items[index] = entity;
        }
    }

    public bool Delete(int id)
    {
        var item = GetById(id);
        return item is not null && _items.Remove(item);
    }
}
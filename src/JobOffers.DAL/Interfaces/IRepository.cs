namespace JobOffers.DAL.Interfaces;

public interface IRepository<T> where T : class
{
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    T Add(T entity);
    void Update(T entity);
    bool Delete(int id);
}
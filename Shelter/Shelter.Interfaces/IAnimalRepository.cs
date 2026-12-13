using Shelter.Model.DataModels;

namespace Shelter.Interfaces
{
    public interface IAnimalRepository
    {
        IEnumerable<Animal> GetAll();
        Animal? GetById(int id);
        void Add(Animal animal);
        void Remove(int id);
    }
}

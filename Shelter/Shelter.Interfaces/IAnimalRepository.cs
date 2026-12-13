using Shelter.Model.DataModels;

namespace Shelter.Interfaces
{
    public interface IAnimalRepository
    {
        void Save(Animal animal);
    }
}

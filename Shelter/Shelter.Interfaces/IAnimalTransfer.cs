using Shelter.Model.DataModels;
namespace Shelter.Interfaces

{
    public interface IAnimalTransfer
    {
        void Transfer(Animal animal, AnimalShelter destination);
    }
}

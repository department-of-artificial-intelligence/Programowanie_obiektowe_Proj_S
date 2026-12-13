using Shelter.Model.DataModels;
namespace Shelter.Interfaces

{
    public interface IEmployeeTransfer
    {
        void Transfer(Employee employee, AnimalShelter destination);
    }
}

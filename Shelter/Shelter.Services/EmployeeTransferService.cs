using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shelter.Interfaces;
using Shelter.Model.DataModels;

namespace Shelter.Services
{
    public class EmployeeTransferService : IEmployeeTransfer
    {
        public void Transfer(Employee employee, AnimalShelter destination)
        {
            if (employee == null)
                throw new ArgumentNullException($"Pracownik nie istnieje.");

            if (destination == null)
                throw new ArgumentNullException($"Schronisko nie istnieje.");

            AnimalShelter? currentShelter = employee.CurrentShelter;

            if (currentShelter == null)
                throw new InvalidOperationException("Zwierzę nie należy do żadnego schroniska.");

            if (currentShelter == destination)
                throw new InvalidOperationException("Zwierzę już znajduje się w tym schronisku.");

            currentShelter.RemoveEmployee(employee);

            destination.AddEmployee(employee);

            Console.WriteLine($"Pracownik {employee.FirstName} {employee.LastName} został(a) przeniesione(a) ze schroniska {currentShelter.Name} do schroniska {destination.Name}.");
        }
    }
}

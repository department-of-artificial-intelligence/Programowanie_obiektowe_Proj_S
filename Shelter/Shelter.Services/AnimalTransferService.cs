using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shelter.Interfaces;
using Shelter.Model.DataModels;

namespace Shelter.Services
{
    public class AnimalTransferService : IAnimalTransfer
    {
        public void Transfer(Animal animal, AnimalShelter destination)
        {
            if (animal == null)
                throw new ArgumentNullException($"Zwierze nie istnieje.");

            if (destination == null)
                throw new ArgumentNullException($"Schronisko nie istnieje.");

            AnimalShelter? currentShelter = animal.CurrentShelter;

            if (currentShelter == null)
                throw new InvalidOperationException("Zwierzę nie należy do żadnego schroniska.");

            if (currentShelter == destination)
                throw new InvalidOperationException("Zwierzę już znajduje się w tym schronisku.");

            currentShelter.RemoveAnimal(animal);

            destination.AddAnimal(animal);

            Console.WriteLine($"Zwierzę {animal.Name} zostało przeniesione ze schroniska {currentShelter.Name} do schroniska {destination.Name}.");
        }
    }
}

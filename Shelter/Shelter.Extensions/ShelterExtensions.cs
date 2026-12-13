using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shelter.Model.DataModels;


namespace Shelter.Utils
{

    public static class ShelterExtensions
    {
        // Liczba zwierząt w schronisku
        public static int GetAnimalCount(this AnimalShelter shelter)
        {
            return shelter.Animals.Count;
        }

        // Pobieranie psów ze schroniska
        public static IEnumerable<Dog> GetDogs(this AnimalShelter shelter)
        {
            return shelter.Animals.OfType<Dog>();
        }

        // Pobieranie kotów ze schroniska
        public static IEnumerable<Cat> GetCats(this AnimalShelter shelter)
        {
            return shelter.Animals.OfType<Cat>();
        }

        // Średni wiek zwierząt w schronisku
        public static double GetAverageAnimalAge(this AnimalShelter shelter)
        {
            if (!shelter.Animals.Any())
                return 0;

            return shelter.Animals.Average(a => a.Age);
        }

        // Najstarsze zwierzę w schronisku
        public static Animal? GetOldestAnimal(this AnimalShelter shelter)
        {
            return shelter.Animals
                .OrderByDescending(a => a.Age)
                .FirstOrDefault();
        }
    }
}

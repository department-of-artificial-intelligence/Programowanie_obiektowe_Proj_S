using Shelter.Model.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shelter.Services
{
    public class AnimalStatisticsService
    {
        // Liczba wszystkich zwierząt
        public int GetTotalAnimals(IEnumerable<Animal> animals){
            return animals.Count();
        }

        // Liczba psów
        public int GetDogsCount(IEnumerable<Animal> animals){
            return animals.Count(a => a is Dog);
        }

        // Liczba kotów
        public int GetCatsCount(IEnumerable<Animal> animals){
            return animals.Count(a => a is Cat);
        }

        // Średni wiek zwierząt
        public double GetAverageAge(IEnumerable<Animal> animals){
            var list = animals.ToList();

            if (!list.Any())
                return 0;

            return list.Average(a => a.Age);
        }

        // Najstarsze zwierzę
        public Animal? GetOldestAnimal(IEnumerable<Animal> animals){
            return animals.OrderByDescending(a => a.Age).FirstOrDefault();
        }

        // Zwierzęta starsze niż podany wiek
        public IEnumerable<Animal> GetAnimalsOlderThan(IEnumerable<Animal> animals, int age){
            return animals.Where(a => a.Age > age);
        }

        // Sortowanie zwierząt według wagi
        public IEnumerable<Animal> SortByWeight(IEnumerable<Animal> animals){
            return animals.OrderBy(a => a.Weight);
        }

        // Lista samych imion zwierząt
        public IEnumerable<string> GetAnimalNames(IEnumerable<Animal> animals){
            return animals.Select(a => a.Name);
        }
    }
}

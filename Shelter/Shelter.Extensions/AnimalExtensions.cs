using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shelter.Model.DataModels;

namespace Shelter.Utils
{
    public static class AnimalExtensions
    {
        // Zwraca wszystkie psy
        public static IEnumerable<Dog> GetDogs(this IEnumerable<Animal> animals){
            return animals.OfType<Dog>();
        }

        // Zwraca wszystkie koty
        public static IEnumerable<Cat> GetCats(this IEnumerable<Animal> animals){
            return animals.OfType<Cat>();
        }

        // Zwraca zwierzęta starsze od podanego wieku
        public static IEnumerable<Animal> OlderThan(this IEnumerable<Animal> animals,int age){
            return animals.Where(a => a.Age > age);
        }

        // Sortuje zwierzęta rosnąco według wieku
        public static IEnumerable<Animal> OrderByAge(this IEnumerable<Animal> animals){
            return animals.OrderBy(a => a.Age);
        }

        // Sortuje zwierzęta malejąco według wieku
        public static IEnumerable<Animal> OrderByAgeDescending(this IEnumerable<Animal> animals){
            return animals.OrderByDescending(a => a.Age);
        }

        // Oblicza średni wiek zwierząt
        public static double GetAverageAge(this IEnumerable<Animal> animals){
            var list = animals.ToList();
            if (!list.Any())
                return 0;
            return list.Average(a => a.Age);
        }

        // Zwraca najstarsze zwierzę
        public static Animal? GetOldestAnimal(this IEnumerable<Animal> animals){
            return animals
                .OrderByDescending(a => a.Age)
                .FirstOrDefault();
        }

        // Zwraca najcięższe zwierzę
        public static Animal? GetHeaviestAnimal(this IEnumerable<Animal> animals){
            return animals
                .OrderByDescending(a => a.Weight)
                .FirstOrDefault();
        }

        // Wyszukuje zwierzęta w podanym przedziale wagowym
        public static IEnumerable<Animal> GetAnimalsInWeightRange(
            this IEnumerable<Animal> animals,
            double min,
            double max)
        {
            return animals.Where(a =>
                a.Weight >= min && a.Weight <= max);
        }
    }
}
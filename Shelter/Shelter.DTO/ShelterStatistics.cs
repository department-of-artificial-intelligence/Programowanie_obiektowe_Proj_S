using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shelter.DTO
{
    public class ShelterStatistics
    {
        public string ShelterName { get; set; }
        public int TotalAnimals { get; set; }
        public int DogsCount { get; set; }
        public int CatsCount { get; set; }
        public double AverageAge { get; set; }
        public ShelterStatistics(string shelterName, int totalAnimals, int dogsCount, int catsCount, double averageAge){
            ShelterName = shelterName;
            TotalAnimals = totalAnimals;
            DogsCount = dogsCount;
            CatsCount = catsCount;
            AverageAge = averageAge;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shelter.DTO
{
    public class SpeciesStatistics{
        public string Species { get; set; }
        public int Count { get; set; }
        public double AverageAge { get; set; }
        public SpeciesStatistics(string species, int count, double averageAge){
            Species = species;
            Count = count;
            AverageAge = averageAge;
        }
    }
}

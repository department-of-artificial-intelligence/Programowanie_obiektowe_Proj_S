using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shelter.DTO
{
    public class AgeGroupStatistics
    {
        public string AgeGroup { get; set; }
        public int Count { get; set; }
        public AgeGroupStatistics(string ageGroup, int count){
            AgeGroup = ageGroup;
            Count = count;
        }
    }
}

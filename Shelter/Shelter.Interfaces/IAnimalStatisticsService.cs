using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shelter.DTO;

namespace Shelter.Interfaces
{
    public interface IAnimalStatisticsService{
        int GetTotalAnimals();
        IEnumerable<ShelterStatistics> GetStatisticsByShelter();
        IEnumerable<SpeciesStatistics> GetStatisticsBySpecies();
        IEnumerable<AgeGroupStatistics> GetStatisticsByAge();
        ShelterStatistics? GetMostPopulatedShelter();
    }
}

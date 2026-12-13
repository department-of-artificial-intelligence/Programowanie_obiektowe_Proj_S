using Shelter.Interfaces;
using Shelter.Services;
using Shelter.Model.DataModels;
namespace Shelter.Tests
{
    public class AnimalUnitTests
    {
        private readonly IAnimalStatisticsService _statisticsService;
        public AnimalUnitTests(IAnimalStatisticsService statisticsService){
            _statisticsService = statisticsService;
        }

        [Fact]
        public void GetMostPopulatedShelterTest() {
            _statisticsService.GetMostPopulatedShelter();
        }
        [Fact]
        public void GetTotalAnimalsTest(){
            _statisticsService.GetTotalAnimals();
        }
        [Fact]
        public void GetStatisticsByAgeTest(){
            _statisticsService.GetStatisticsByAge();
        }
        [Fact]
        public void GetStatisticsByShelterTest(){
            _statisticsService.GetStatisticsByShelter();
        }
        [Fact]
        public void GetStatisticsBySpeciesTest(){
            _statisticsService.GetStatisticsBySpecies();
        }
    }
}
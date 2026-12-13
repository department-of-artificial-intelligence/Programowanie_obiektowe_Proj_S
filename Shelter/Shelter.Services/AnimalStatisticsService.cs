using Shelter.DTO;
using Shelter.Interfaces;
using Shelter.Model.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shelter.Services
{
    public class AnimalStatisticsService : IAnimalStatisticsService
    {
        private readonly IAnimalRepository Repository;
        public AnimalStatisticsService(IAnimalRepository repository)
        {
            Repository = repository;
        }
        // Liczba wszystkich zwierząt
        public int GetTotalAnimals(){
            return Repository.GetAll().Count();
        }
        // Statystyki według schronisk
        public IEnumerable<ShelterStatistics> GetStatisticsByShelter()
        {
            return Repository.GetAll()
                .GroupBy(a => a.CurrentShelter?.Name ?? "Brak schroniska")
                .Select(g => new ShelterStatistics(
                    g.Key,
                    g.Count(),
                    g.Count(a => a is Dog),
                    g.Count(a => a is Cat),
                    g.Average(a => a.Age)
                ))
                .ToList();
        }
        // Statystyki według gatunku
        public IEnumerable<SpeciesStatistics> GetStatisticsBySpecies()
        {
            return Repository.GetAll()
                .GroupBy(a => a.Species)
                .Select(g => new SpeciesStatistics(
                    g.Key,
                    g.Count(),
                    g.Average(a => a.Age)
                ))
                .ToList();
        }
        // Statystyki według przedziałów wiekowych
        public IEnumerable<AgeGroupStatistics> GetStatisticsByAge()
        {
            return Repository.GetAll()
                .GroupBy(a =>
                    a.Age < 2 ? "Młode (0-1)" :
                    a.Age < 7 ? "Dorosłe (2-6)" :
                    "Starsze (7+)")
                .Select(g => new AgeGroupStatistics(
                    g.Key,
                    g.Count()
                ))
                .ToList();
        }
        // Schronisko z największą liczbą zwierząt
        public ShelterStatistics? GetMostPopulatedShelter()
        {
            return GetStatisticsByShelter()
                .OrderByDescending(s => s.TotalAnimals)
                .FirstOrDefault();
        }
    }
}

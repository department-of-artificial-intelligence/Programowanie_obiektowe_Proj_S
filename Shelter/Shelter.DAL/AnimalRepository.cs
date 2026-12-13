using Shelter.Interfaces;
using Shelter.Model.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Shelter.DAL
{
    public class AnimalRepository : IAnimalRepository
    {
        private readonly ApplicationDbContext _context;

        public AnimalRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Animal> GetAll()
        {
            return _context.Animals
                .Include(a => a.CurrentShelter)
                .ToList();
        }

        public Animal? GetById(int id)
        {
            return _context.Animals
                .Include(a => a.CurrentShelter)
                .FirstOrDefault(a => a.Id == id);
        }

        public void Add(Animal animal)
        {
            if (animal == null)
                throw new ArgumentNullException(nameof(animal));

            _context.Animals.Add(animal);
            _context.SaveChanges();
        }

        public void Remove(int id)
        {
            var animal = GetById(id);

            if (animal == null)
                return;

            _context.Animals.Remove(animal);
            _context.SaveChanges();
        }
    }
}

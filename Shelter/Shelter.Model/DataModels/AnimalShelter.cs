using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shelter.Model.DataModels
{
    public class AnimalShelter
    {
        public List<Animal> Animals { get; set; }
        public List<Employee> Employees { get; set; }
        public List<Kennel> Kennels { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public AnimalShelter(int id, string name, string address)
        {
            Id = id;
            Name = name;
            Address = address;
            Animals = new List<Animal>();
            Employees = new List<Employee>();
            Kennels = new List<Kennel>();
        }

        // Kompozycja - schronisko tworzy swoje boksy
        public void AddKennel(int id, int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Nieprawidłowa pojemność.");
            if (Kennels.Any(k => k.Id == id))
                throw new InvalidOperationException($"Boks o id {id} już istnieje.");

            Kennels.Add(new Kennel(id, capacity));
        }

        // Asocjacja - schronisko przyjmuje zwierzę
        public void AddAnimal(Animal animal)
        {
            if (Animals.Contains(animal))
                throw new InvalidOperationException($"Zwierze {animal.Name} już istnieje w tym schronisku.");

            Animals.Add(animal);
            animal.CurrentShelter = this;
        }
        public void AddEmployee(Employee employee)
        {
            if (Employees.Contains(employee))
                throw new InvalidOperationException($"Pracownik {employee.FirstName} {employee.LastName} jest już zatrudniony w tym schronisku.");

            Employees.Add(employee);
            employee.CurrentShelter = this;
        }
        public void RemoveAnimal(Animal animal)
        {
            if (Animals.Contains(animal)){
                Animals.Remove(animal);
                if (animal.CurrentShelter == this)
                    animal.CurrentShelter = null;
            }
            else
                throw new InvalidOperationException($"Zwierze {animal.Name} nie istnieje w tym schronisku.");
        }
        public void RemoveEmployee(Employee employee)
        {
            if (Employees.Contains(employee))
            {
                Employees.Remove(employee);
                if (employee.CurrentShelter == this)
                    employee.CurrentShelter = null;
            }
            else
                throw new InvalidOperationException($"Pracownik {employee.FirstName} {employee.LastName} nie jest zatrudniony w tym schronisku.");
        }
    }
}
using System.Collections.Generic;

namespace Project.Model
{
    public class Restaurant
    {
        public int Id { get; private set; }
        public string Name { get; set; } = string.Empty;
        public string Adress { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public int? ManagerId { get; set; }
        public Employee? Manager { get; set; }

        public List<Employee> Employees { get; set; } = new();
        public List<Dish> Menu { get; set; } = new();

        public int StorageId { get; set; }
        public Storage Storage { get; set; } = null!;

        public Restaurant() { }

        public Restaurant(int id, string name, string adress, string phone, Employee manager, List<Employee> employees, List<Dish> menu, Storage storage)
        {
            Id = id;
            Name = name;
            Adress = adress;
            Phone = phone;
            Manager = manager;
            ManagerId = manager?.Id;
            Employees = employees ?? new List<Employee>();
            Menu = menu ?? new List<Dish>();
            Storage = storage;
            StorageId = storage.Id;
        }
    }
}
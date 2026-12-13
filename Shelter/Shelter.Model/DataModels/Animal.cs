using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shelter.Model.DataModels
{

    public abstract class Animal
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        public AnimalShelter? CurrentShelter { get; internal set; }
        protected Animal(int id, string name, int age, double weight){
            Id = id;
            Name = name;
            Age = age;
            Weight = weight;
        }
        public abstract string Species { get; }
        public virtual string GetDescription(){
            return $"{Name}, gatunek: {Species}, wiek: {Age} lat";
        }
    }
}
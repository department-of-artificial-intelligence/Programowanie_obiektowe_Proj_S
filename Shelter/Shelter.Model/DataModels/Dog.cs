using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shelter.Model.DataModels
{
    public class Dog : Animal
    {
        public string Breed { get; set; }
        public Dog(int id, string name, int age, double weight, string breed) : base(id, name, age, weight)
        {
            Breed = breed;
        }
        public override string Species => "Pies";
        public override string GetDescription(){
            return $"{Name} - pies rasy {Breed}, wiek: {Age} lat";
        }
    }
}

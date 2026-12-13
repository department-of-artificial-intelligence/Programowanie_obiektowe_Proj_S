using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shelter.Model.DataModels
{

    public class Cat : Animal
    {
        public string Breed { get; set; }
        public Cat(string name, int age, double weight, string breed) : base(name, age, weight){
            Breed = breed;
        }
        public override string Species => "Kot";
        public override string GetDescription(){
            return $"{Name} - kot rasy {Breed}, wiek: {Age} lat";
        }
    }
}

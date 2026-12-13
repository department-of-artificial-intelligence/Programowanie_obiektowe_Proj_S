using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shelter.Model.DataModels
{
    public class Kennel
    {
        public int Id { get; }
        public int Capacity { get; }
        public Kennel(int id, int capacity){
            Id = id;
            Capacity = capacity;
        }
    }
}

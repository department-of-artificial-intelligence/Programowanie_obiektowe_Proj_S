using System;
using System.Collections.Generic;
using System.Text;

namespace Korepetycje.Model
{
    public abstract class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Phone_Number { get; set; }
        public string Address { get; set; }
        public Schedule Schedule { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Korepetycje.Services.DTO
{
    public class PersonDTO
    {
        public string Name { get; }
        public string Surname { get; }
        public string PhoneNumber { get; }
        public string Address { get; }
        public string LevelOfEducation { get; }

        public PersonDTO(string name, string surname, string phoneNumber, string address, string levelOfEducation)
        {
            Name = name;
            Surname = surname;
            PhoneNumber = phoneNumber;
            Address = address;
            LevelOfEducation = levelOfEducation;
        }
    }
}

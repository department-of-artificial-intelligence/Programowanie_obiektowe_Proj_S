using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project1.Model;

namespace Services.Extensions
{
    public static class BranchExtensions
    {
        public static void DisplayInfo(this Branch branch)
        {
            Console.WriteLine($"BranchInfo:{branch.Id}/{branch.Name}/{branch.Address}/{branch.City}/{branch.PhoneNumber}/{branch.OpeningHours}");
        }
        public static void DisplayEmployees(this Branch branch)
        {
            foreach(Employee e in branch.Employees)
            {
                e.DisplayInfo();
            }
        }
        public static void DisplayCars(this Branch branch)
        {
            foreach(Car c in branch.Cars)
            {
                c.DisplayInfo();
            }
        }
    }
}

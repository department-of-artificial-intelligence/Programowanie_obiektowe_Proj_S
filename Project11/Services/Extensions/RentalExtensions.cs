using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Project1.Model;

namespace Services.Extensions
{
    public static class RentalExtensions
    {
        public static void DisplayInfo(this Rental rental)
        {
            Console.WriteLine($"RentalInfo:{rental.Id}/{rental.StartDate}/{rental.EndDate}/{rental.TotalPrice}/{rental.Status}");
        }
    }
}

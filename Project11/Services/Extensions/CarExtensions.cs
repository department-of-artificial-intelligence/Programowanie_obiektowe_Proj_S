using System;
using Project1.Model;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Extensions
{
    public static class CarExtensions
    {
        public static void DisplayInfo(this Car car)
        {
            Console.WriteLine($"CarInfo:{car.Id}/{car.Model}/{car.EnginePower}/{car.PricePerHour}/{car.Status}/{car.BranchId}");
        }
    }
}

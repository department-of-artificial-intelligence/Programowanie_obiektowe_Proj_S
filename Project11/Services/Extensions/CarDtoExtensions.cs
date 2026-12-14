using System;
using Project1.Model;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DTO.Car;

namespace Services.Extensions
{
    public static class CarDtoExtensions
    {
        public static void DisplayInfo(this CarDto car)
        {
            Console.WriteLine($"ID: {car.Id} | {car.Model} | Power: {car.EnginePower} | Price/hr: {car.PricePerHour} | Status: {car.Status} | Branch ID: {car.BranchId}");
        }
    }
}

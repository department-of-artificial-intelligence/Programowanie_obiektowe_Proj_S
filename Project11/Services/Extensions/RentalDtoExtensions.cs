using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Project1.Model;
using Services.DTO.Rental;

namespace Services.Extensions
{
    public static class RentalDtoExtensions
    {
        public static void DisplayInfo(this RentalDto rental)
        {
            Console.WriteLine($"ID: {rental.Id} | Car ID: {rental.CarId} | Customer ID: {rental.CustomerId} | Start: {rental.StartDate:g} | Total: {rental.TotalPrice}");
        }
    }
}

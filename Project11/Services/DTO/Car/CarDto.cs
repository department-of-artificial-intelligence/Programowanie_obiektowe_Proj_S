using Project1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.DTO.Car
{
    public class CarDto
    {
        public string Model { get; set; }
        public int Id { get; set; }
        public decimal EnginePower { get; set; }
        public decimal PricePerHour { get; set; }
        public CarStatus Status { get; set; }
        public int BranchId { get; set; }
    }
}

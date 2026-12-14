using Services.DTO.Car;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project1.Model;

namespace Services.Mapping
{
    public static class CarMapping
    {
        public static CarDto ToDto(this Car car)
        {
            return new CarDto
            {
                Model = car.Model,
                Id = car.Id,
                EnginePower = car.EnginePower,
                PricePerHour = car.PricePerHour,
                Status = car.Status,
                BranchId = car.BranchId,
            };
        }
        public static Car ToEntity(this CreateCarDto dto)
        {
            return new Car(dto.Model, dto.EnginePower, dto.PricePerHour, dto.BranchId);
        }
        public static void UpdateEntity(this Car car, UpdateCarDto dto)
        {
            car.Model = dto.Model;
            car.EnginePower = dto.EnginePower;
            car.PricePerHour = dto.PricePerHour;
            car.BranchId = dto.BranchId;
        }
    }
}

using Services.DTO.Rental;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project1.Model;
using Model;

namespace Services.Mapping
{
    public static class RentalMapping
    {
        public static RentalDto ToDto(this Rental rental)
        {
            return new RentalDto
            {
                Id = rental.Id,
                CarId = rental.CarId,
                CustomerId = rental.CustomerId,
                StartDate = rental.StartDate,
                EndDate = rental.EndDate,
                TotalPrice = rental.TotalPrice,
            };
        }
        public static Rental ToEntity(this CreateRentalDto dto)
        {
            return new Rental(dto.CarId, dto.CustomerId, dto.StartDate);
        }
    }
}

using Services.DTO.Branch;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Project1.Model;

namespace Services.Mapping
{
    public static class BranchMapping
    {
        public static BranchDto ToDto(this Branch branch)
        {
            return new BranchDto
            {
                Id = branch.Id,
                Name = branch.Name,
                Address = branch.Address,
                City = branch.City,
                PhoneNumber = branch.PhoneNumber,
                OpeningHours = branch.OpeningHours,
            };
        }
        public static Branch ToEntity(this CreateBranchDto dto)
        {
            return new Branch(0, dto.Name, dto.Address, dto.City, dto.PhoneNumber, dto.OpeningHours);
        }
        public static void UpdateEntity(this Branch branch, UpdateBranchDto dto)
        {
            branch.Name = dto.Name;
            branch.Address = dto.Address;
            branch.City = dto.City;
            branch.PhoneNumber = dto.PhoneNumber;
            branch.OpeningHours = dto.OpeningHours;
        }
    }
}

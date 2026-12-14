using DAL;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DTO.Rental;

namespace Services.Services
{
    public class RentalService:IRentalService
    {
        private readonly AppDbContext _dbContext;
        public RentalService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<RentalDto>> GetAllAsync()
        {
            v
        }
    }
}

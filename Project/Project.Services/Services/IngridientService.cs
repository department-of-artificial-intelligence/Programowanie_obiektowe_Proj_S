
using Mapster;
using Microsoft.EntityFrameworkCore;
using Project.DAL;
using Project.Model;
using Project.Model.DataModels;
using Project.Services.DTOs;
using Project.Services.Interfaces;

namespace Project.Services.Services
{
    public class IngridientService(ApplicationDbContext dbContext) : IIngridientService
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        public async Task UpdatePrice(int ingridientId, decimal newPrice)
        {
            var ingridient = await _dbContext.Ingridients.FirstOrDefaultAsync(x => x.Id == ingridientId);
            ArgumentNullException.ThrowIfNull(ingridient);

            if (newPrice <= 0)
                throw new ArgumentOutOfRangeException(nameof(newPrice), "must be > 0");
            ingridient.UnitPrice = newPrice;
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddIngridient(CreateIngridientDto newIngridient)
        {
            ArgumentNullException.ThrowIfNull(newIngridient);

            var ingridientMapped = newIngridient.Adapt<Ingridient>();
            _dbContext.Ingridients.Add(ingridientMapped);

            await _dbContext.SaveChangesAsync();
        }
    }
}

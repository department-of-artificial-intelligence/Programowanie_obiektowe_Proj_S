

using Microsoft.EntityFrameworkCore;
using Project.DAL;
using Project.Model.DataModels;
using Project.Services.Interfaces;

namespace Project.Services.Services
{
    public class DishIngridientService(ApplicationDbContext dbContext): IDishIngridientService
    {
        private readonly ApplicationDbContext _dbContext = dbContext; 
        public async Task ChangeQuantity(int dishIngridientId, decimal quintity)
        {
            if (quintity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quintity), "must be > 0");

            var dishIngridient = await _dbContext.DishIngridients.FirstOrDefaultAsync(x => x.Id == dishIngridientId);
            ArgumentNullException.ThrowIfNull(dishIngridient);

            dishIngridient.Quantity = quintity;
            await _dbContext.SaveChangesAsync();
        }

        public async Task ChangeIngridient(int dishIngridientId, int ingridientId)
        {
            var ingridient = await _dbContext.Ingridients.FirstOrDefaultAsync(x => x.Id == ingridientId);
            ArgumentNullException.ThrowIfNull(ingridient);

            var dishIngridient = await _dbContext.DishIngridients.FirstOrDefaultAsync(x => x.Id == dishIngridientId);
            ArgumentNullException.ThrowIfNull(dishIngridient);

            dishIngridient.Ingridient = ingridient;
            await _dbContext.SaveChangesAsync();
        }

    }
}

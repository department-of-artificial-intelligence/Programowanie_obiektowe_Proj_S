using Microsoft.EntityFrameworkCore;
using Gemini.DAL;
using Gemini.dataModel;
using Gemini.DTO;

namespace Gemini.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly PharmacyDbContext _context;

        public InventoryService(PharmacyDbContext context)
        {
            _context = context;
        }

        public List<InventoryItemDto> GetAll()
        {
            return _context.PharmacyInventories
                .AsNoTracking()
                .Select(i => new InventoryItemDto
                {
                    Id = i.Id,
                    PharmacyName = i.Pharmacy != null ? i.Pharmacy.Name : "Nieznana apteka",
                    MedicineName = i.Medicine != null ? i.Medicine.Name : "Nieznany lek",
                    Quantity = i.Quantity,
                    ExpiryDate = i.ExpiryDate,
                    BatchNumber = i.BatchNumber
                })
                .ToList();
        }

        public void Add(CreateInventoryDto dto)
        {
            var inventory = new PharmacyInventory
            {
                PharmacyId = dto.PharmacyId,
                MedicineId = dto.MedicineId,
                Quantity = dto.Quantity,
                ExpiryDate = dto.ExpiryDate,
                BatchNumber = dto.BatchNumber
            };

            _context.PharmacyInventories.Add(inventory);
            _context.SaveChanges();
        }

        public bool UpdateQuantity(int inventoryId, int newQuantity)
        {
            if (newQuantity < 0) return false;

            var item = _context.PharmacyInventories.Find(inventoryId);
            if (item == null) return false;

            item.Quantity = newQuantity;
            _context.SaveChanges();
            return true;
        }

        public bool Delete(int inventoryId)
        {
            var item = _context.PharmacyInventories.Find(inventoryId);
            if (item == null) return false;

            _context.PharmacyInventories.Remove(item);
            _context.SaveChanges();
            return true;
        }
    }
}
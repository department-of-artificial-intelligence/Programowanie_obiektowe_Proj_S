using Microsoft.EntityFrameworkCore;
using Gemini.DAL;
using Gemini.DTO;

namespace Gemini.Services
{
    public class PharmacyStatisticsService : IPharmacyStatisticsService
    {
        private readonly PharmacyDbContext _context;

        public PharmacyStatisticsService(PharmacyDbContext context)
        {
            _context = context;
        }

        public List<MedicineDto> GetMedicinesByCategory(int categoryId)
        {
            return _context.Medicines
                .Where(m => m.CategoryId == categoryId)
                .OrderBy(m => m.Name)
                .AsNoTracking()
                .Select(m => new MedicineDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Price = m.Price,
                    Barcode = m.Barcode,
                    RequiresPrescription = m.RequiresPrescription,
                    CategoryName = m.Category != null ? m.Category.Name : "Brak kategorii"
                })
                .ToList();
        }

        public List<MedicineDto> GetPrescriptionMedicines()
        {
            return _context.Medicines
                .Where(m => m.RequiresPrescription)
                .AsNoTracking()
                .Select(m => new MedicineDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Price = m.Price,
                    Barcode = m.Barcode,
                    RequiresPrescription = m.RequiresPrescription,
                    CategoryName = m.Category != null ? m.Category.Name : "Brak kategorii"
                })
                .ToList();
        }

        public decimal GetAverageMedicinePrice()
        {
            if (!_context.Medicines.Any()) return 0m;
            return _context.Medicines.Average(m => m.Price);
        }

        public List<InventoryItemDto> GetLowStockItems(int threshold = 10)
        {
            return _context.PharmacyInventories
                .Where(i => i.Quantity < threshold)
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

        public Dictionary<string, decimal> GetTotalSalesByPharmacy()
        {
            return _context.Sales
                .GroupBy(s => s.Pharmacy!.Name)
                .Select(g => new
                {
                    PharmacyName = g.Key ?? "Unknown Pharmacy",
                    TotalAmount = g.Sum(s => s.TotalAmount)
                })
                .ToDictionary(x => x.PharmacyName, x => x.TotalAmount);
        }

        public Dictionary<string, int> GetMedicineCountByCategory()
        {
            return _context.Medicines
                .GroupBy(m => m.Category!.Name)
                .Select(g => new
                {
                    CategoryName = g.Key ?? "Uncategorized",
                    Count = g.Count()
                })
                .ToDictionary(x => x.CategoryName, x => x.Count);
        }

        public List<MedicineSalesSummaryDto> GetTopSellingMedicines()
        {
            return _context.SaleItems
                .GroupBy(si => si.Medicine!.Name)
                .Select(g => new MedicineSalesSummaryDto
                {
                    MedicineName = g.Key ?? "Unknown",
                    TotalQuantitySold = g.Sum(si => si.Quantity),
                    TotalRevenue = g.Sum(si => si.Quantity * si.UnitPrice)
                })
                .OrderByDescending(dto => dto.TotalQuantitySold)
                .ToList();
        }
    }
}
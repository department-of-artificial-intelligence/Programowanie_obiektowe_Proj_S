using Microsoft.EntityFrameworkCore;
using Gemini.DAL;
using Gemini.dataModel;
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

        public List<Medicine> GetMedicinesByCategory(int categoryId)
        {
            return _context.Medicines
                .Where(m => m.CategoryId == categoryId)
                .OrderBy(m => m.Name)
                .ToList();
        }

        public List<Medicine> GetPrescriptionMedicines()
        {
            return _context.Medicines
                .Where(m => m.RequiresPrescription)
                .AsNoTracking()
                .ToList();
        }

        public decimal GetAverageMedicinePrice()
        {
            if (!_context.Medicines.Any()) return 0m;
            return _context.Medicines.Average(m => m.Price);
        }

        public List<PharmacyInventory> GetLowStockItems(int threshold = 10)
        {
            return _context.PharmacyInventories
                .Include(i => i.Pharmacy)
                .Include(i => i.Medicine)
                .Where(i => i.Quantity < threshold)
                .AsNoTracking()
                .ToList();
        }

        public Dictionary<string, decimal> GetTotalSalesByPharmacy()
        {
            return _context.Sales
                .GroupBy(s => s.Pharmacy.Name)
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
                .GroupBy(m => m.Category.Name)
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
                .GroupBy(si => si.Medicine.Name)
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
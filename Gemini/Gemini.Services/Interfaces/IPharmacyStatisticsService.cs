using Gemini.DTO;

namespace Gemini.Services
{
    public interface IPharmacyStatisticsService
    {
        List<MedicineDto> GetMedicinesByCategory(int categoryId);
        List<MedicineDto> GetPrescriptionMedicines();
        decimal GetAverageMedicinePrice();
        List<InventoryItemDto> GetLowStockItems(int threshold = 10);

        Dictionary<string, decimal> GetTotalSalesByPharmacy();
        Dictionary<string, int> GetMedicineCountByCategory();
        List<MedicineSalesSummaryDto> GetTopSellingMedicines();
    }
}
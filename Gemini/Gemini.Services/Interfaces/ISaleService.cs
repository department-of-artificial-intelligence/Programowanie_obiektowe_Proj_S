using Gemini.DTO;
using Gemini.DTO.Results;

namespace Gemini.Services
{
    public interface ISaleService
    {
        List<InventoryItemDto> GetAvailableStockForPharmacy(int pharmacyId);
        SaleReceiptDto ProcessSale(CreateSaleDto dto);
    }
}
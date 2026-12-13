using Gemini.DTO;

namespace Gemini.Services
{
    public interface IInventoryService
    {
        List<InventoryItemDto> GetAll();
        void Add(CreateInventoryDto dto);
        bool UpdateQuantity(int inventoryId, int newQuantity);
        bool Delete(int inventoryId);
    }
}
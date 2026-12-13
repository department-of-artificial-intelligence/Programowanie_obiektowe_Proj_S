namespace Gemini.DTO
{
    public class InventoryItemDto
    {
        public int Id { get; set; }
        public string PharmacyName { get; set; } = string.Empty;
        public string MedicineName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
    }
}
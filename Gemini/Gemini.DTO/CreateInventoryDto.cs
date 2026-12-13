namespace Gemini.DTO
{
    public class CreateInventoryDto
    {
        public int PharmacyId { get; set; }
        public int MedicineId { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
    }
}
namespace Gemini.DTO.Results
{
    public class SaleReceiptDto
    {
        public int SaleId { get; set; }
        public string PharmacyName { get; set; } = string.Empty;
        public string MedicineName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public int RemainingStock { get; set; }
        public DateTime SaleDate { get; set; }
    }
}
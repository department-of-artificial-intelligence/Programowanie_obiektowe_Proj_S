namespace Gemini.DTO
{
    public class CreateSaleDto
    {
        public int PharmacyId { get; set; }
        public int MedicineId { get; set; }
        public int Quantity { get; set; }
        public string? PatientPesel { get; set; }
    }
}
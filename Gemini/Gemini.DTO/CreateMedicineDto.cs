namespace Gemini.DTO
{
    public class CreateMedicineDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public bool RequiresPrescription { get; set; }
        public int CategoryId { get; set; }
    }
}
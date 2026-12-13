namespace Gemini.DTO
{
    public class MedicineDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public bool RequiresPrescription { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
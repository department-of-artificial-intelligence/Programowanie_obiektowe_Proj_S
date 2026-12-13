using Microsoft.EntityFrameworkCore;
using Gemini.DAL;
using Gemini.dataModel;
using Gemini.DTO;

namespace Gemini.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly PharmacyDbContext _context;

        public MedicineService(PharmacyDbContext context)
        {
            _context = context;
        }

        public List<MedicineDto> GetAll()
        {
            return _context.Medicines
                .AsNoTracking()
                .Select(m => new MedicineDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Price = m.Price,
                    Barcode = m.Barcode,
                    RequiresPrescription = m.RequiresPrescription,
                    CategoryName = m.Category != null ? m.Category.Name : "Brak kategorii"
                })
                .ToList();
        }

        public MedicineDto? GetById(int id)
        {
            return _context.Medicines
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new MedicineDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Price = m.Price,
                    Barcode = m.Barcode,
                    RequiresPrescription = m.RequiresPrescription,
                    CategoryName = m.Category != null ? m.Category.Name : "Brak kategorii"
                })
                .FirstOrDefault();
        }

        public void Add(CreateMedicineDto dto)
        {
            var medicine = new Medicine
            {
                Name = dto.Name,
                Price = dto.Price,
                Barcode = dto.Barcode,
                RequiresPrescription = dto.RequiresPrescription,
                CategoryId = dto.CategoryId
            };

            _context.Medicines.Add(medicine);
            _context.SaveChanges();
        }

        public bool Update(int id, CreateMedicineDto dto)
        {
            var existing = _context.Medicines.Find(id);
            if (existing == null) return false;

            existing.Name = dto.Name;
            existing.Price = dto.Price;
            existing.Barcode = dto.Barcode;
            existing.RequiresPrescription = dto.RequiresPrescription;
            existing.CategoryId = dto.CategoryId;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var medicine = _context.Medicines.Find(id);
            if (medicine == null) return false;

            _context.Medicines.Remove(medicine);
            _context.SaveChanges();
            return true;
        }
    }
}
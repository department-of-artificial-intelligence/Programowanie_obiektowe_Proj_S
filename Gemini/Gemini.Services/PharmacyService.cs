using Microsoft.EntityFrameworkCore;
using Gemini.DAL;
using Gemini.dataModel;
using Gemini.DTO;

namespace Gemini.Services
{
    public class PharmacyService : IPharmacyService
    {
        private readonly PharmacyDbContext _context;

        public PharmacyService(PharmacyDbContext context)
        {
            _context = context;
        }

        public List<PharmacyDto> GetAll()
        {
            return _context.Pharmacies
                .AsNoTracking()
                .Select(p => new PharmacyDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    City = p.City,
                    Address = p.Address,
                    PostalCode = p.PostalCode,
                    Phone = p.Phone
                })
                .ToList();
        }

        public PharmacyDto? GetById(int id)
        {
            return _context.Pharmacies
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new PharmacyDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    City = p.City,
                    Address = p.Address,
                    PostalCode = p.PostalCode,
                    Phone = p.Phone
                })
                .FirstOrDefault();
        }

        public void Add(CreatePharmacyDto dto)
        {
            var pharmacy = new Pharmacy
            {
                Name = dto.Name,
                City = dto.City,
                Address = dto.Address,
                PostalCode = dto.PostalCode,
                Phone = dto.Phone
            };

            _context.Pharmacies.Add(pharmacy);
            _context.SaveChanges();
        }

        public bool Update(int id, CreatePharmacyDto dto)
        {
            var existing = _context.Pharmacies.Find(id);
            if (existing == null) return false;

            existing.Name = dto.Name;
            existing.City = dto.City;
            existing.Address = dto.Address;
            existing.PostalCode = dto.PostalCode;
            existing.Phone = dto.Phone;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var pharmacy = _context.Pharmacies.Find(id);
            if (pharmacy == null) return false;

            _context.Pharmacies.Remove(pharmacy);
            _context.SaveChanges();
            return true;
        }
    }
}
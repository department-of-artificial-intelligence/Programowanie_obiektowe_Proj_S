using Gemini.DTO;

namespace Gemini.Services
{
    public interface IPharmacyService
    {
        List<PharmacyDto> GetAll();
        PharmacyDto? GetById(int id);
        void Add(CreatePharmacyDto dto);
        bool Update(int id, CreatePharmacyDto dto);
        bool Delete(int id);
    }
}
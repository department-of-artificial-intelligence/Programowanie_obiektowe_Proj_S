using Gemini.DTO;

namespace Gemini.Services
{
    public interface IMedicineService
    {
        List<MedicineDto> GetAll();
        MedicineDto? GetById(int id);
        void Add(CreateMedicineDto dto);
        bool Update(int id, CreateMedicineDto dto);
        bool Delete(int id);
    }
}
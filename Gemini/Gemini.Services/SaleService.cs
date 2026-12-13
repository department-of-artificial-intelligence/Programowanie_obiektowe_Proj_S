using Gemini.DAL;
using Gemini.dataModel;
using Gemini.DTO;
using Gemini.DTO.Results;
using Microsoft.EntityFrameworkCore;

namespace Gemini.Services
{
    public class SaleService : ISaleService
    {
        private readonly PharmacyDbContext _context;

        public SaleService(PharmacyDbContext context)
        {
            _context = context;
        }

        public List<InventoryItemDto> GetAvailableStockForPharmacy(int pharmacyId)
        {
            return _context.PharmacyInventories
                .Where(i => i.PharmacyId == pharmacyId && i.Quantity > 0)
                .AsNoTracking()
                .Select(i => new InventoryItemDto
                {
                    Id = i.MedicineId,
                    PharmacyName = i.Pharmacy != null ? i.Pharmacy.Name : string.Empty,
                    MedicineName = i.Medicine != null ? i.Medicine.Name : "Nieznany lek",
                    Quantity = i.Quantity,
                    ExpiryDate = i.ExpiryDate,
                    BatchNumber = i.BatchNumber
                })
                .ToList();
        }

        public SaleReceiptDto ProcessSale(CreateSaleDto dto)
        {
            if (dto.Quantity <= 0)
                throw new InvalidOperationException("Ilość musi być większa od zera.");

            var pharmacy = _context.Pharmacies.Find(dto.PharmacyId)
                ?? throw new InvalidOperationException("Nie znaleziono wybranej apteki.");

            var medicine = _context.Medicines.Find(dto.MedicineId)
                ?? throw new InvalidOperationException("Nie znaleziono wybranego leku.");

            var cashier = _context.Users.FirstOrDefault()
                ?? throw new InvalidOperationException("Brak kasjera w bazie danych (tabela Users jest pusta).");

            if (medicine.RequiresPrescription && !IsValidPesel(dto.PatientPesel))
                throw new InvalidOperationException("Lek wymaga recepty — podano nieprawidłowy numer PESEL.");

            var inventory = _context.PharmacyInventories
                .FirstOrDefault(i => i.PharmacyId == dto.PharmacyId && i.MedicineId == dto.MedicineId);

            if (inventory == null || inventory.Quantity < dto.Quantity)
                throw new InvalidOperationException(
                    $"Niewystarczający stan magazynowy w aptece {pharmacy.Name} (dostępne: {inventory?.Quantity ?? 0} szt.).");

            inventory.Quantity -= dto.Quantity;

            decimal total = medicine.Price * dto.Quantity;
            var sale = new Sale
            {
                PharmacyId = pharmacy.Id,
                UserId = cashier.Id,
                SaleDate = DateTime.Now,
                TotalAmount = total,
                SaleItems = new List<SaleItem>
                {
                    new SaleItem
                    {
                        MedicineId = medicine.Id,
                        Quantity = dto.Quantity,
                        UnitPrice = medicine.Price
                    }
                }
            };

            _context.Sales.Add(sale);
            _context.SaveChanges();

            return new SaleReceiptDto
            {
                SaleId = sale.Id,
                PharmacyName = pharmacy.Name,
                MedicineName = medicine.Name,
                Quantity = dto.Quantity,
                UnitPrice = medicine.Price,
                TotalAmount = total,
                RemainingStock = inventory.Quantity,
                SaleDate = sale.SaleDate
            };
        }

        private static bool IsValidPesel(string? pesel)
        {
            if (string.IsNullOrWhiteSpace(pesel) || pesel.Length != 11 || !pesel.All(char.IsDigit))
                return false;

            int[] weights = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
            int sum = 0;
            for (int i = 0; i < 10; i++)
                sum += (pesel[i] - '0') * weights[i];

            int control = (10 - (sum % 10)) % 10;
            return control == (pesel[10] - '0');
        }
    }
}
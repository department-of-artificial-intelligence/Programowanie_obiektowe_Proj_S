using Wypozyczalnia.DAL;
using Wypozyczalnia.DTO.Klienci;
using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Logic.Mapowanie;
using Microsoft.EntityFrameworkCore;

namespace Wypozyczalnia.Logic;

public class KlientService : IKlientService {
    private readonly ApplicationDbContext _context;

    public KlientService(ApplicationDbContext context) {
        _context = context;
    }

    public List<KlientResult> PobierzWszystkich() {
        var klienci = _context.Klienci.AsNoTracking().ToList();
        return klienci.Select(k => k.ToResult()).ToList();
    }
}
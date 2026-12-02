using Wypozyczalnia.DAL;
using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic;

public class KlientService : IKlientService {
    private readonly ApplicationDbContext _context;

    public KlientService(ApplicationDbContext context) {
        _context = context;
    }

    public List<Klient> PobierzWszystkich() {
        return _context.Klienci.ToList();
    }
}
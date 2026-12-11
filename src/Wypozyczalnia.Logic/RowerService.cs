using Wypozyczalnia.DAL;
using Wypozyczalnia.DTO.Rowery;
using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Logic.Mapowanie;
using Wypozyczalnia.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Wypozyczalnia.Logic;
public class RowerService : IRowerService {
    private readonly ApplicationDbContext _context;
    
    public RowerService(ApplicationDbContext context) {
        _context = context;
    }
    public bool CzyDostepny(Rower rower) {
        return rower.Status == StatusRoweru.Dostepny;
    }

    public List<RowerResult> PobierzWszystkie() {
        var rowery = _context.Rowery.AsNoTracking().ToList();
        return rowery.Select(r => r.ToResult()).ToList();
    }

    public void ZmienStatus(Rower rower, StatusRoweru nowyStatus) {
        rower.Status = nowyStatus;
    }

    public RowerResult DodajRower(DodajRowerDto dto) {
        Rower rower = dto.CzyElektryczny ? new RowerElektryczny(dto.Nazwa, dto.CenaZaGodzine)
            : new RowerMiejski(dto.Nazwa, dto.CenaZaGodzine);

        _context.Rowery.Add(rower);
        _context.SaveChanges();

        return rower.ToResult();
    }

    public List<RowerResult> PobierzGdzie(Expression<Func<Rower, bool>> filtr) {
        var rowery = _context.Rowery
            .AsNoTracking()
            .Where(filtr)
            .ToList();
        return rowery.Select(r=> r.ToResult()).ToList();
    }
}

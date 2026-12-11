namespace Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.DTO.Rowery;
using Wypozyczalnia.Model;
using System.Linq.Expressions;

public interface IRowerService {
    List<RowerResult> PobierzWszystkie();
    void ZmienStatus(Rower rower, StatusRoweru nowyStatus);
    bool CzyDostepny(Rower rower);
    RowerResult DodajRower(DodajRowerDto dto);
    List<RowerResult> PobierzGdzie(Expression<Func<Rower, bool>> filtr);
}

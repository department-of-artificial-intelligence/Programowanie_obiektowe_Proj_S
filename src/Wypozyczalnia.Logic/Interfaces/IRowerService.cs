namespace Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.DTO.Rowery;
using Wypozyczalnia.Model;

public interface IRowerService {
    List<RowerResult> PobierzWszystkie();
    void ZmienStatus(Rower rower, StatusRoweru nowyStatus);
    bool CzyDostepny(Rower rower);
    RowerResult DodajRower(DodajRowerDto dto);
}

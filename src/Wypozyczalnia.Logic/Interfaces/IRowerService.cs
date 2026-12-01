namespace Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Model;

public interface IRowerService {
    void ZmienStatus(Rower rower, StatusRoweru nowyStatus);
    bool CzyDostepny(Rower rower);
}

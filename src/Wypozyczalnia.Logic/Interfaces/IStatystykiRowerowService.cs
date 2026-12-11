using Wypozyczalnia.DTO.Rowery;
using Wypozyczalnia.DTO.Statystyki;

namespace Wypozyczalnia.Logic.Interfaces;

public interface IStatystykiRowerowService {
    int LiczbaDostepnych();
    decimal SredniaCenaZaGodzine();
    RowerResult? NajdrozszyRower();
    List<StatystykaTypuRoweru> StatystykiTypow();
}
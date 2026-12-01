using Wypozyczalnia.DTO.Statystyki;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic.Interfaces;

public interface IStatystykiRowerowService {
    int LiczbaDostepnych(IEnumerable<Rower> rowery);
    decimal SredniaCenaZaGodzine(IEnumerable<Rower> rowery);
    Rower? NajdrozszyRower(IEnumerable<Rower> rowery);
    List<Rower> DostepneTanszeNiz(IEnumerable<Rower> rowery, decimal maksCena);

    List<StatystykaTypuRoweru> StatystykiTypow(IEnumerable<Rower> rowery);
}
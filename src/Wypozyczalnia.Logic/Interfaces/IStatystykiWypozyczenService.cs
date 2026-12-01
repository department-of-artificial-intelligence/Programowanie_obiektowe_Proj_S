using Wypozyczalnia.DTO.Statystyki;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic.Interfaces;

public interface IStatystykiWypozyczenService {
    decimal LacznyPrzychod(IEnumerable<Wypozyczenie> wypozyczenia);
    List<StatystykaKlienta> StatystykiKlientow(IEnumerable<Wypozyczenie> wypozyczenia);
}
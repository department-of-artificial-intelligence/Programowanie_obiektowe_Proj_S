using Wypozyczalnia.DTO.Statystyki;

namespace Wypozyczalnia.Logic.Interfaces;

public interface IStatystykiWypozyczenService {
    decimal LacznyPrzychod();
    List<StatystykaKlienta> StatystykiKlientow();
}
using Wypozyczalnia.DTO.Wypozyczenia;


namespace Wypozyczalnia.Logic.Interfaces;

public interface IWypozyczenieService {
    List<WypozyczenieResult> PobierzWszystkie();
    List<WypozyczenieResult> PobierzAktywne();
    WypozyczenieResult Wypozycz(int klientId, int rowerId, DateTime start, DateTime koniec);
    WypozyczenieResult Zakoncz(int wypozyczenieId);
}
namespace Wypozyczalnia.DTO.Statystyki;

// klasa widokowa
public class StatystykaKlienta {
    public string Imie { get; set; } = string.Empty;
    public int LiczbaWypozyczen { get; set; }
    public decimal LacznaKwota { get; set; }

    public override string ToString() {
        return $"{Imie}: wypożyczeń {LiczbaWypozyczen}, zapłacił {LacznaKwota} zł";
    }
}
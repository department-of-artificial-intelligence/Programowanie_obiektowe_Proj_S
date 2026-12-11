using Wypozyczalnia.Utils.Abstractions;
namespace Wypozyczalnia.DTO.Wypozyczenia;

public class WypozyczenieResult : IPrintable {
    public int Id { get; set; }
    public string Klient { get; set; } = string.Empty;
    public string Rower { get; set; } = string.Empty;
    public DateTime DataStart { get; set; }
    public DateTime DataKonca { get; set; }
    public bool Zakonczone { get; set; }
    public decimal Kwota { get; set; }

    public override string ToString() =>
        $"WYPOŻYCZENIE {Id}: {Klient} -> {Rower}, {DataStart:g} – {DataKonca:g}, " +
        (Zakonczone ? $"zakończone, {Kwota} zł" : "aktywne");
}
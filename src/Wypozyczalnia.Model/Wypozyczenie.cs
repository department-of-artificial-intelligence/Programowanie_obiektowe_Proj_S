namespace Wypozyczalnia.Model;

using Wypozyczalnia.Utils.Abstractions;

public class Wypozyczenie : IPrintable {
    public int Id { get; set; }

    public Klient Klient { get; set; } = null!;
    public Rower Rower { get; set; } = null!;

    public DateTime DataStart { get; set; }
    public DateTime DataKonca { get; set; }
    public bool Zakonczone { get; set; }

    public Platnosc Platnosc { get; set; } = null!;

    private Wypozyczenie() { }
    public Wypozyczenie(Klient klient, Rower rower, DateTime start,
        DateTime koniec) {
        Klient = klient;
        Rower = rower;
        DataStart = start;
        DataKonca = koniec;
        Platnosc = new Platnosc();
    }
    public override string ToString() =>
        $"WYPOŻYCZENIE {Id}: {Klient.Imie} -> {Rower.Nazwa}, " +
        $"{DataStart:g} – {DataKonca:g}, {(Zakonczone ? "zakończone" : "aktywne")}";
}

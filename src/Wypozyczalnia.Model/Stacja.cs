namespace Wypozyczalnia.Model;

using Wypozyczalnia.Utils.Abstractions;

public class Stacja : IPrintable {
    public int Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;

    public List<Rower> Rowery { get; set; } = [];

    public Stacja() { }
    public Stacja(string nazwa, string adres) {
        Nazwa = nazwa;
        Adres = adres;
    }
    public override string ToString() =>
        $"STACJA {Id}: {Nazwa}, {Adres}, rowerów: {Rowery.Count}";
}
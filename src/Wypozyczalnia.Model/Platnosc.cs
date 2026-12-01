namespace Wypozyczalnia.Model;
using System;

public class Platnosc : IPrintable {
    public int Id { get; set; }
    public decimal Kwota { get; set; }
    public bool CzyOplacona { get; set; }

    public Platnosc() { }
    public override string ToString() =>
        $"PŁATNOŚĆ {Id}: {Kwota} zł, {(CzyOplacona ? "opłacona" : "nieopłacona")}";
}
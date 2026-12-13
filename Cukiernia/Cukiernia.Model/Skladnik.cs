using System;

namespace Cukiernia.Model;

public class Skladnik : IWyswietlalny
{
    public int ID { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public int Ilosc { get; set; }
    public decimal Cena { get; set; }

    public Skladnik() { }

    public Skladnik(int id, string nazwa, int ilosc, decimal cena)
    {
        ID = id;
        Nazwa = nazwa;
        Ilosc = ilosc;
        Cena = cena;
    }

    public bool sprawdz(string nazwa)
    {
        return string.Equals(this.Nazwa, nazwa, StringComparison.OrdinalIgnoreCase) && this.Ilosc > 0;
    }

    public string PobierzOpisWiersza()
    {
        return $"[ID: {ID}] {Nazwa,-15} | Ilość: {Ilosc,4} szt. | Cena: {Cena:C}";
    }
}

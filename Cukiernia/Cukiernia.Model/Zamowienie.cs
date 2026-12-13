using System.Collections.Generic;
using System.Linq;

namespace Cukiernia.Model;

public class Zamowienie : IWyswietlalny
{
    public int IDZamowienia { get; set; }
    public int KlientID { get; set; }
    public List<Skladnik> Skladniki { get; set; } = new List<Skladnik>();
    public string Status { get; set; } = "Nowe";
    public decimal CenaBazowa { get; set; }
    public decimal CenaKoncowa { get; set; }

    public Zamowienie() { }

    public Zamowienie(int idSzablonu)
    {
        Status = "Nowe";

        if (idSzablonu == 1) // Sernik
        {
            Skladniki.Add(new Skladnik(1, "Ser", 1, 15.00m));
            Skladniki.Add(new Skladnik(2, "Cukier", 1, 5.00m));
        }
        else if (idSzablonu == 2) // Szarlotka
        {
            Skladniki.Add(new Skladnik(3, "Jabłka", 5, 2.00m));
            Skladniki.Add(new Skladnik(4, "Mąka", 1, 3.00m));
        }

        obliczCene();
    }

    public Zamowienie(List<Skladnik> customSkladniki)
    {
        Status = "Nowe";
        if (customSkladniki != null)
        {
            Skladniki = customSkladniki;
        }
        obliczCene();
    }

    public decimal obliczCene()
    {
        CenaBazowa = Skladniki.Sum(s => s.Cena * s.Ilosc);
        CenaKoncowa = CenaBazowa;
        return CenaBazowa;
    }

    public decimal cenaPoZnizce(decimal znizka)
    {
        if (CenaBazowa == 0)
        {
            obliczCene();
        }
        CenaKoncowa = CenaBazowa - (CenaBazowa * znizka);
        return CenaKoncowa;
    }

    public void zmienStatus(string nowyStatus)
    {
        if (!string.IsNullOrWhiteSpace(nowyStatus))
        {
            Status = nowyStatus;
        }
    }

    public string PobierzOpisWiersza()
    {
        string listaSkl = string.Join(", ", Skladniki.Select(s => $"{s.Nazwa} x{s.Ilosc}"));
        return $"[ID: {IDZamowienia}] KlientID: {KlientID} | Status: {Status,-15} | Bazowa: {CenaBazowa:C} | Końcowa: {CenaKoncowa:C} | Składniki: {listaSkl}";
    }
}

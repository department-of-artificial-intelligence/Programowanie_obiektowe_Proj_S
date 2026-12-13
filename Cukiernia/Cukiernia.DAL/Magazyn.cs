using System;
using System.Collections.Generic;
using System.Linq;
using Cukiernia.Model;

namespace Cukiernia.DAL;

public class Magazyn
{
    private static readonly Lazy<Magazyn> _instance = new(() => new Magazyn());
    public static Magazyn Instance => _instance.Value;

    public List<Skladnik> Skladniki { get; set; } = new List<Skladnik>();
    public List<Zamowienie> Zamowienia { get; set; } = new List<Zamowienie>();
    public List<Uzytkownik> Uzytkownicy { get; set; } = new List<Uzytkownik>();
    public List<Dostawa> Dostawy { get; set; } = new List<Dostawa>();

    private int _kolejneIdZamowienia = 1;
    private int _kolejneIdDostawy = 1;
    private bool _zainicjalizowano;

    private Magazyn() { }

    public int PobierzKolejneIdZamowienia() => _kolejneIdZamowienia++;

    public int PobierzKolejneIdDostawy() => _kolejneIdDostawy++;

    public int PobierzKolejneIdUzytkownika() => Uzytkownicy.Any() ? Uzytkownicy.Max(u => u.ID) + 1 : 1;

    public int PobierzKolejneIdSkladnika() => Skladniki.Any() ? Skladniki.Max(s => s.ID) + 1 : 1;

    public void InicjalizujDaneStartowe()
    {
        if (_zainicjalizowano) return;
        _zainicjalizowano = true;

        var admin = new Admin(PobierzKolejneIdUzytkownika(), "Adam", "Kowalski", "admin", "admin123", 8000m, 3);
        Uzytkownicy.Add(admin);

        var menager = new Menager(PobierzKolejneIdUzytkownika(), "Marek", "Kierownik", "marek.k", "haslo1", 5500m, Dzial.Wypiek);
        Uzytkownicy.Add(menager);

        var klient = new Klient(PobierzKolejneIdUzytkownika(), "Jan", "Nowak", "jan.nowak", "start123", true, "ul. Fiołkowa 10, Częstochowa");
        Uzytkownicy.Add(klient);

        var pracownik = new Pracownik(PobierzKolejneIdUzytkownika(), "Piotr", "Piekarski", "piotr.piekarski", "pracownik123", 4000m, menager.Dzial);
        menager.Pracownicy.Add(pracownik);
        Uzytkownicy.Add(pracownik);

        var startoweSkladniki = new List<Skladnik>
        {
            new Skladnik(1, "Ser", 10, 15.0m),
            new Skladnik(2, "Cukier", 20, 5.0m),
            new Skladnik(3, "Jabłka", 25, 2.0m),
            new Skladnik(4, "Mąka", 15, 3.0m)
        };

        var dostawa = new Dostawa(PobierzKolejneIdDostawy(), "Hurtownia Start", startoweSkladniki, DateTime.Now);
        Dostawy.Add(dostawa);

        foreach (var skladnik in startoweSkladniki)
        {
            Skladniki.Add(new Skladnik(skladnik.ID, skladnik.Nazwa, skladnik.Ilosc, skladnik.Cena));
        }
    }
}

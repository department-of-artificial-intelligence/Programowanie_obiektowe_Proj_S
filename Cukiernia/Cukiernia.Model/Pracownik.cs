namespace Cukiernia.Model;

public class Pracownik : Uzytkownik
{
    public Dzial Dzial { get; set; }
    public decimal Wyplata { get; set; }

    public Pracownik() { }

    public Pracownik(int id, string imie, string nazwisko, string login, string haslo, decimal wyplata, Dzial dzial)
        : base(id, imie, nazwisko, login, haslo)
    {
        Wyplata = wyplata;
        Dzial = dzial;
    }

    public override string PobierzOpisWiersza()
    {
        return $"{base.PobierzOpisWiersza()} | Dział: {Dzial} | Wypłata: {Wyplata:C}";
    }
}

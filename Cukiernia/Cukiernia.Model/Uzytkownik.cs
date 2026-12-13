namespace Cukiernia.Model;

public abstract class Uzytkownik : IWyswietlalny
{
    public int ID { get; set; }
    public string Imie { get; set; } = string.Empty;
    public string Nazwisko { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Haslo { get; set; } = string.Empty;

    protected Uzytkownik() { }

    protected Uzytkownik(int id, string imie, string nazwisko, string login, string haslo)
    {
        ID = id;
        Imie = imie;
        Nazwisko = nazwisko;
        Login = login;
        Haslo = haslo;
    }

    public void zmienHaslo(string noweHaslo)
    {
        if (!string.IsNullOrWhiteSpace(noweHaslo) && noweHaslo.Length >= 4 && noweHaslo != Haslo)
        {
            Haslo = noweHaslo;
        }
    }

    public virtual string PobierzOpisWiersza()
    {
        return $"[ID: {ID}] {GetType().Name,-10} | {Imie} {Nazwisko,-15} | Login: {Login}";
    }
}

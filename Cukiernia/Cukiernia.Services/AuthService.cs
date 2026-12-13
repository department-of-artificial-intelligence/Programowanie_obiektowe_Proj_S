#nullable enable
using System;
using System.Linq;
using Cukiernia.DAL;
using Cukiernia.Model;

namespace Cukiernia.Services;

public class AuthService
{
    private readonly Magazyn _magazyn;

    public AuthService() : this(Magazyn.Instance) { }

    public AuthService(Magazyn magazyn)
    {
        _magazyn = magazyn ?? throw new ArgumentNullException(nameof(magazyn));
    }

    public (bool Sukces, string Komunikat, Uzytkownik? Uzytkownik) Zaloguj(string login, string haslo)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(haslo))
        {
            return (false, "Login i hasło nie mogą być puste.", null);
        }

        string szukanyLogin = login.Trim();
        var uzytkownik = _magazyn.Uzytkownicy.FirstOrDefault(u =>
            string.Equals(u.Login, szukanyLogin, StringComparison.OrdinalIgnoreCase) &&
            u.Haslo == haslo);

        if (uzytkownik == null)
        {
            return (false, "Błędny login lub hasło.", null);
        }

        return (true, $"Zalogowano: {uzytkownik.Imie} {uzytkownik.Nazwisko} | ID: {uzytkownik.ID} | Rola: {uzytkownik.GetType().Name}", uzytkownik);
    }

    public (bool Sukces, string Komunikat) ZmienHaslo(Uzytkownik? uzytkownik, string noweHaslo)
    {
        if (uzytkownik == null)
        {
            return (false, "Musisz być zalogowany, aby zmienić hasło.");
        }

        if (string.IsNullOrWhiteSpace(noweHaslo) || noweHaslo.Length < 4 || noweHaslo == uzytkownik.Haslo)
        {
            return (false, "Nie zmieniono hasła — nowe hasło musi mieć min. 4 znaki, nie być puste i różnić się od obecnego.");
        }

        uzytkownik.Haslo = noweHaslo;
        return (true, "Hasło zostało zmienione.");
    }
}

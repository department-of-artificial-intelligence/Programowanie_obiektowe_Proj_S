using System;
using System.Collections.Generic;
using System.Linq;
using Projekt_SiecKin.SystemKin;

namespace Projekt_SiecKin
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;

    namespace SystemKin
    {
        // =========================================================
        // ENUMY
        // =========================================================

        public enum Zmiana
        {
            Poranna,
            Poludniowa,
            Wieczorna
        }

        public enum StatusBiletu
        {
            Aktywny,
            Anulowany
        }

        // =========================================================
        // INTERFEJSY
        // =========================================================

        public interface IOcenialny
        {
            void DodajRecenzje(Recenzja recenzja);
            bool UsunRecenzje(int id);
            double ObliczSredniaOcen();
        }

        public interface IPlatnosc
        {
            bool ZrealizujPlatnosc(decimal kwota);
        }

        // =========================================================
        // SIEC KIN I ZARZADZANIE
        // =========================================================

        public class SiecCinema
        {
            private readonly List<Kino> _kina = new();

            public IEnumerable<Kino> Kina => _kina.AsReadOnly();

            public void DodajKino(Kino kino)
            {
                ArgumentNullException.ThrowIfNull(kino);
                if (_kina.Any(k => k.Id == kino.Id))
                    throw new InvalidOperationException("Kino o takim ID już istnieje.");

                _kina.Add(kino);
            }

            public bool UsunKino(int id)
            {
                Kino? kino = ZnajdzKino(id);
                return kino != null && _kina.Remove(kino);
            }

            public Kino? ZnajdzKino(int id) => _kina.FirstOrDefault(k => k.Id == id);

            public void WyswietlKina()
            {
                foreach (Kino kino in _kina)
                    Console.WriteLine(kino);
            }

            public override string ToString() => $"Sieć kin: {_kina.Count} kin";
        }

        public class Kino
        {
            public int Id { get; }
            public string Nazwa { get; set; }
            public string Adres { get; set; }

            public ZPracownikami Pracownicy { get; }
            public ZKlientami Klienci { get; }
            public ZSalami Sale { get; }
            public ZRepertuarem Repertuar { get; }
            public ZSeansami Seanse { get; }
            public SprzedazBiletow Sprzedaz { get; }

            public Kino(int id, string nazwa, string adres)
            {
                if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
                Id = id;
                Nazwa = string.IsNullOrWhiteSpace(nazwa) ? throw new ArgumentException("Nazwa jest wymagana.") : nazwa;
                Adres = string.IsNullOrWhiteSpace(adres) ? throw new ArgumentException("Adres jest wymagany.") : adres;

                Pracownicy = new ZPracownikami();
                Klienci = new ZKlientami();
                Sale = new ZSalami();
                Repertuar = new ZRepertuarem();
                Seanse = new ZSeansami();
                Sprzedaz = new SprzedazBiletow(this);
            }

            public override string ToString() => $"Kino #{Id}: {Nazwa}, {Adres}";
        }

        public class ZPracownikami
        {
            private readonly List<Pracownik> _pracownicy = new();
            public IEnumerable<Pracownik> Pracownicy => _pracownicy.AsReadOnly();

            public void Dodaj(Pracownik pracownik)
            {
                ArgumentNullException.ThrowIfNull(pracownik);
                if (_pracownicy.Any(p => p.Id == pracownik.Id))
                    throw new InvalidOperationException("Pracownik o takim ID już istnieje.");
                _pracownicy.Add(pracownik);
            }

            public bool Usun(int id)
            {
                Pracownik? p = Znajdz(id);
                return p != null && _pracownicy.Remove(p);
            }

            public Pracownik? Znajdz(int id) => _pracownicy.FirstOrDefault(p => p.Id == id);

            public void Wyswietl()
            {
                foreach (Pracownik p in _pracownicy) Console.WriteLine(p);
            }

            public decimal ObliczLaczneWynagrodzenia() => _pracownicy.Sum(p => p.ObliczWyplate());

            public override string ToString() => $"Zarządzanie pracownikami: {_pracownicy.Count} osób";
        }

        public class ZKlientami
        {
            private readonly List<Klient> _klienci = new();
            public IEnumerable<Klient> Klienci => _klienci.AsReadOnly();

            public void Dodaj(Klient klient)
            {
                ArgumentNullException.ThrowIfNull(klient);
                if (_klienci.Any(k => k.Id == klient.Id))
                    throw new InvalidOperationException("Klient o takim ID już istnieje.");
                _klienci.Add(klient);
            }

            public bool Usun(int id)
            {
                Klient? k = Znajdz(id);
                return k != null && _klienci.Remove(k);
            }

            public Klient? Znajdz(int id) => _klienci.FirstOrDefault(k => k.Id == id);

            public void Wyswietl()
            {
                foreach (Klient k in _klienci) Console.WriteLine(k);
            }

            public override string ToString() => $"Zarządzanie klientami: {_klienci.Count} osób";
        }

        public class ZSalami
        {
            private readonly List<Sala> _sale = new();
            public IEnumerable<Sala> Sale => _sale.AsReadOnly();

            public void Dodaj(Sala sala)
            {
                ArgumentNullException.ThrowIfNull(sala);
                if (_sale.Any(s => s.Numer == sala.Numer))
                    throw new InvalidOperationException("Sala o takim numerze już istnieje.");
                _sale.Add(sala);
            }

            public bool Usun(int numer)
            {
                Sala? sala = Znajdz(numer);
                return sala != null && _sale.Remove(sala);
            }

            public Sala? Znajdz(int numer) => _sale.FirstOrDefault(s => s.Numer == numer);

            public override string ToString() => $"Zarządzanie salami: {_sale.Count} sal";
        }

        public class ZRepertuarem : IEnumerable<PozycjaRepertuaru>
        {
            private readonly List<PozycjaRepertuaru> _pozycje = new();
            public IEnumerable<PozycjaRepertuaru> Pozycje => _pozycje.AsReadOnly();

            public void DodajFilm(Film film)
            {
                ArgumentNullException.ThrowIfNull(film);
                if (_pozycje.Count >= 15)
                    throw new InvalidOperationException("Repertuar może zawierać maksymalnie 15 pozycji.");
                if (_pozycje.Any(p => p.Film.Id == film.Id))
                    throw new InvalidOperationException("Ten film jest już w repertuarze.");

                _pozycje.Add(new PozycjaRepertuaru(_pozycje.Count + 1, film));
            }

            public bool UsunFilm(int numer)
            {
                PozycjaRepertuaru? pozycja = ZnajdzFilm(numer);
                if (pozycja == null) return false;

                _pozycje.Remove(pozycja);
                for (int i = 0; i < _pozycje.Count; i++)
                    _pozycje[i].ZmienNumer(i + 1);

                return true;
            }

            public PozycjaRepertuaru? ZnajdzFilm(int numer) =>
                _pozycje.FirstOrDefault(p => p.Numer == numer);

            public void WyswietlRepertuar()
            {
                foreach (PozycjaRepertuaru pozycja in _pozycje)
                    Console.WriteLine(pozycja);
            }

            public IEnumerator<PozycjaRepertuaru> GetEnumerator() => _pozycje.GetEnumerator();
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

            public override string ToString() => $"Repertuar: {_pozycje.Count}/15 pozycji";
        }

        public class ZSeansami
        {
            private readonly List<Seans> _seanse = new();
            public IEnumerable<Seans> Seanse => _seanse.AsReadOnly();

            public void Dodaj(Seans seans)
            {
                ArgumentNullException.ThrowIfNull(seans);
                if (Znajdz(seans.Id) != null)
                    throw new InvalidOperationException("Seans o takim ID już istnieje.");
                if (SprawdzKonfliktTerminu(seans))
                    throw new InvalidOperationException("Sala jest już zajęta w tym czasie.");
                _seanse.Add(seans);
            }

            public bool Usun(int id)
            {
                Seans? seans = Znajdz(id);
                return seans != null && _seanse.Remove(seans);
            }

            public Seans? Znajdz(int id) => _seanse.FirstOrDefault(s => s.Id == id);

            public void Wyswietl()
            {
                foreach (Seans seans in _seanse) Console.WriteLine(seans);
            }

            public bool SprawdzKonfliktTerminu(Seans nowySeans)
            {
                DateTime poczatek = nowySeans.DataIGodzina;
                DateTime koniec = poczatek.Add(nowySeans.Film.CzasTrwania);

                return _seanse.Any(s =>
                {
                    if (s.Sala.Numer != nowySeans.Sala.Numer) return false;
                    DateTime innyPoczatek = s.DataIGodzina;
                    DateTime innyKoniec = innyPoczatek.Add(s.Film.CzasTrwania);
                    return poczatek < innyKoniec && innyPoczatek < koniec;
                });
            }

            public override string ToString() => $"Zarządzanie seansami: {_seanse.Count} seansów";
        }

        public class SprzedazBiletow
        {
            private readonly List<Zamowienie> _zamowienia = new();
            private readonly Kino _kino;
            private int _kolejnyNumer = 1;

            public IEnumerable<Zamowienie> Zamowienia => _zamowienia.AsReadOnly();

            public SprzedazBiletow(Kino kino) => _kino = kino ?? throw new ArgumentNullException(nameof(kino));

            public Zamowienie UtworzZamowienie(Klient klient)
            {
                ArgumentNullException.ThrowIfNull(klient);
                if (!_kino.Klienci.Klienci.Any(k => k.Id == klient.Id))
                    throw new InvalidOperationException("Klient nie jest zarejestrowany w tym kinie.");

                Zamowienie zamowienie = new(_kolejnyNumer++, klient);
                _zamowienia.Add(zamowienie);
                return zamowienie;
            }

            public Zamowienie? ZnajdzZamowienie(int numer) =>
                _zamowienia.FirstOrDefault(z => z.Numer == numer);

            public bool OplacZamowienie(int numer, IPlatnosc platnosc)
            {
                Zamowienie? zamowienie = ZnajdzZamowienie(numer);
                if (zamowienie == null) return false;
                return zamowienie.Oplac(platnosc);
            }

            public bool AnulujZamowienie(int numer)
            {
                Zamowienie? zamowienie = ZnajdzZamowienie(numer);
                if (zamowienie == null) return false;
                zamowienie.Anuluj();
                return true;
            }

            public void WyswietlZamowienia()
            {
                foreach (Zamowienie z in _zamowienia) Console.WriteLine(z);
            }

            public override string ToString() => $"Sprzedaż biletów: {_zamowienia.Count} zamówień";
        }

        // =========================================================
        // PRACOWNICY
        // =========================================================

        public abstract class Pracownik
        {
            public int Id { get; }
            public string Imie { get; set; }
            public string Nazwisko { get; set; }
            public decimal WynagrodzeniePodstawowe { get; set; }

            protected Pracownik(int id, string imie, string nazwisko, decimal wynagrodzeniePodstawowe)
            {
                if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
                if (wynagrodzeniePodstawowe < 0) throw new ArgumentOutOfRangeException(nameof(wynagrodzeniePodstawowe));
                Id = id;
                Imie = string.IsNullOrWhiteSpace(imie) ? throw new ArgumentException("Imię jest wymagane.") : imie;
                Nazwisko = string.IsNullOrWhiteSpace(nazwisko) ? throw new ArgumentException("Nazwisko jest wymagane.") : nazwisko;
                WynagrodzeniePodstawowe = wynagrodzeniePodstawowe;
            }

            public abstract decimal ObliczWyplate();

            public override string ToString() => $"Pracownik #{Id}: {Imie} {Nazwisko}, \n   pensja podstawowa: {WynagrodzeniePodstawowe:C}";
        }

        public class Manager : Pracownik
        {
            public decimal DodatekProcentowy { get; set; }

            public Manager(int id, string imie, string nazwisko, decimal pensja, decimal dodatekProcentowy)
                : base(id, imie, nazwisko, pensja)
            {
                if (dodatekProcentowy < 0) throw new ArgumentOutOfRangeException(nameof(dodatekProcentowy));
                DodatekProcentowy = dodatekProcentowy;
            }

            public override decimal ObliczWyplate() =>
                WynagrodzeniePodstawowe * (1 + DodatekProcentowy / 100m);

            public override string ToString() => $"Manager: {base.ToString()}, dodatek: {DodatekProcentowy}%";
        }

        public abstract class PracownikGodzinowy : Pracownik
        {
            public decimal GodzinyPracyWTygodniu { get; set; }
            public Zmiana Zmiana { get; set; }

            protected PracownikGodzinowy(int id, string imie, string nazwisko, decimal stawkaGodzinowa,
                decimal godzinyPracyWTygodniu, Zmiana zmiana)
                : base(id, imie, nazwisko, stawkaGodzinowa)
            {
                if (godzinyPracyWTygodniu < 0) throw new ArgumentOutOfRangeException(nameof(godzinyPracyWTygodniu));
                GodzinyPracyWTygodniu = godzinyPracyWTygodniu;
                Zmiana = zmiana;
            }

            public decimal ObliczDodatekZaZmiane()
            {
                decimal procent = Zmiana switch
                {
                    Zmiana.Wieczorna => 0.20m,
                    Zmiana.Poludniowa => 0.10m,
                    _ => 0m
                };
                return WynagrodzeniePodstawowe * GodzinyPracyWTygodniu * procent;
            }

            public override string ToString() =>
                $"{base.ToString()}, godzin/tydzień: {GodzinyPracyWTygodniu}, zmiana: {Zmiana}";
        }

        public class Kasjer : PracownikGodzinowy
        {
            public DateTime DataWaznosciBadanSanepidu { get; set; }

            public Kasjer(int id, string imie, string nazwisko, decimal stawkaGodzinowa,
                decimal godziny, Zmiana zmiana, DateTime dataWaznosciBadan)
                : base(id, imie, nazwisko, stawkaGodzinowa, godziny, zmiana)
            {
                DataWaznosciBadanSanepidu = dataWaznosciBadan;
            }

            public override decimal ObliczWyplate() =>
                WynagrodzeniePodstawowe * GodzinyPracyWTygodniu + ObliczDodatekZaZmiane();

            public override string ToString() =>
                $"Kasjer: {base.ToString()}, badania ważne do: {DataWaznosciBadanSanepidu:d}";
        }

        public class Bileter : PracownikGodzinowy
        {
            public Bileter(int id, string imie, string nazwisko, decimal stawkaGodzinowa,
                decimal godziny, Zmiana zmiana)
                : base(id, imie, nazwisko, stawkaGodzinowa, godziny, zmiana) { }

            public override decimal ObliczWyplate() =>
                WynagrodzeniePodstawowe * GodzinyPracyWTygodniu + ObliczDodatekZaZmiane();

            public override string ToString() => $"Bileter: {base.ToString()}";
        }

        // =========================================================
        // FILMY, REPERTUAR I RECENZJE
        // =========================================================

        public class Film : IOcenialny
        {
            private readonly List<Recenzja> _recenzje = new();

            public int Id { get; }
            public string Tytul { get; set; }
            public string Gatunek { get; set; }
            public int OgraniczenieWiekowe { get; set; }
            public int RokProdukcji { get; set; }
            public TimeSpan CzasTrwania { get; set; }
            public string Rezyser { get; set; }
            public IEnumerable<Recenzja> Recenzje => _recenzje.AsReadOnly();

            public Film(int id, string tytul, string gatunek, int ograniczenieWiekowe,
                int rokProdukcji, TimeSpan czasTrwania, string rezyser)
            {
                if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
                if (ograniczenieWiekowe < 0) throw new ArgumentOutOfRangeException(nameof(ograniczenieWiekowe));
                if (czasTrwania <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(czasTrwania));
                Id = id;
                Tytul = string.IsNullOrWhiteSpace(tytul) ? throw new ArgumentException("Tytuł jest wymagany.") : tytul;
                Gatunek = string.IsNullOrWhiteSpace(gatunek) ? throw new ArgumentException("Gatunek jest wymagany.") : gatunek;
                OgraniczenieWiekowe = ograniczenieWiekowe;
                RokProdukcji = rokProdukcji;
                CzasTrwania = czasTrwania;
                Rezyser = string.IsNullOrWhiteSpace(rezyser) ? throw new ArgumentException("Reżyser jest wymagany.") : rezyser;
            }

            public void DodajRecenzje(Recenzja recenzja)
            {
                ArgumentNullException.ThrowIfNull(recenzja);
                if (_recenzje.Any(r => r.Id == recenzja.Id))
                    throw new InvalidOperationException("Recenzja o takim ID już istnieje.");
                _recenzje.Add(recenzja);
            }

            public bool UsunRecenzje(int id)
            {
                Recenzja? r = _recenzje.FirstOrDefault(x => x.Id == id);
                return r != null && _recenzje.Remove(r);
            }

            public double ObliczSredniaOcen() =>
                _recenzje.Count == 0 ? 0 : _recenzje.Average(r => r.Ocena);

            public override string ToString() =>
                $"Film #{Id}: {Tytul} ({RokProdukcji}), {Gatunek}, {CzasTrwania}, reż. {Rezyser}, recenzje: {_recenzje.Count}";
        }

        public class PozycjaRepertuaru
        {
            public int Numer { get; private set; }
            public Film Film { get; private set; }

            public PozycjaRepertuaru(int numer, Film film)
            {
                if (numer < 1 || numer > 15) throw new ArgumentOutOfRangeException(nameof(numer));
                Numer = numer;
                Film = film ?? throw new ArgumentNullException(nameof(film));
            }

            public void ZmienFilm(Film nowyFilm)
            {
                Film = nowyFilm ?? throw new ArgumentNullException(nameof(nowyFilm));
            }

            internal void ZmienNumer(int nowyNumer)
            {
                if (nowyNumer < 1 || nowyNumer > 15) throw new ArgumentOutOfRangeException(nameof(nowyNumer));
                Numer = nowyNumer;
            }

            public override string ToString() => $"{Numer}. {Film.Tytul}";
        }

        public class Recenzja
        {
            public int Id { get; }
            public Klient Klient { get; }
            public int Ocena { get; private set; }
            public string Tresc { get; private set; }
            public DateTime DataDodania { get; }

            public Recenzja(int id, Klient klient, int ocena, string tresc)
            {
                if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
                Id = id;
                Klient = klient ?? throw new ArgumentNullException(nameof(klient));
                UstawOcene(ocena);
                Tresc = tresc ?? string.Empty;
                DataDodania = DateTime.Now;
            }

            public void EdytujRecenzje(int nowaOcena, string nowaTresc)
            {
                UstawOcene(nowaOcena);
                Tresc = nowaTresc ?? string.Empty;
            }

            private void UstawOcene(int ocena)
            {
                if (ocena < 1 || ocena > 5) throw new ArgumentOutOfRangeException(nameof(ocena), "Ocena musi być z zakresu 1–5.");
                Ocena = ocena;
            }

            public override string ToString() => $"Recenzja #{Id}: {Ocena}/5, autor: {Klient.Imie} {Klient.Nazwisko}";
        }

        // =========================================================
        // KLIENCI
        // =========================================================

        public class Klient
        {
            public int Id { get; }
            public string Imie { get; set; }
            public string Nazwisko { get; set; }
            public DateTime DataUrodzenia { get; set; }
            public decimal Znizka { get; set; } // np. 0.10m oznacza 10%

            public Klient(int id, string imie, string nazwisko, DateTime dataUrodzenia)
            {
                if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
                Id = id;
                Imie = string.IsNullOrWhiteSpace(imie) ? throw new ArgumentException("Imię jest wymagane.") : imie;
                Nazwisko = string.IsNullOrWhiteSpace(nazwisko) ? throw new ArgumentException("Nazwisko jest wymagane.") : nazwisko;
                DataUrodzenia = dataUrodzenia;
                Znizka = ObliczZnizke();
            }

            public int ObliczWiek(DateTime? dzien = null)
            {
                DateTime data = dzien ?? DateTime.Today;
                int wiek = data.Year - DataUrodzenia.Year;
                if (DataUrodzenia.Date > data.AddYears(-wiek)) wiek--;
                return wiek;
            }

            public decimal ObliczZnizke()
            {
                int wiek = ObliczWiek();
                return wiek < 18 || wiek >= 65 ? 0.20m : 0m;
            }

            public override string ToString() => $"Klient #{Id}: {Imie} {Nazwisko}, wiek: {ObliczWiek()}";
        }

        // =========================================================
        // SALE I MIEJSCA
        // =========================================================

        public class Sala
        {
            private readonly List<Miejsce> _miejsca = new();

            public int Numer { get; }
            public bool CzyVIP { get; set; }
            public IEnumerable<Miejsce> Miejsca => _miejsca.AsReadOnly();

            public Sala(int numer, bool czyVIP = false)
            {
                if (numer <= 0) throw new ArgumentOutOfRangeException(nameof(numer));
                Numer = numer;
                CzyVIP = czyVIP;
            }

            public void DodajMiejsce(Miejsce miejsce)
            {
                ArgumentNullException.ThrowIfNull(miejsce);
                if (_miejsca.Any(m => m.Numer == miejsce.Numer))
                    throw new InvalidOperationException("Miejsce o takim numerze już istnieje w sali.");
                _miejsca.Add(miejsce);
            }

            public bool UsunMiejsce(int numer)
            {
                Miejsce? miejsce = ZnajdzMiejsce(numer);
                return miejsce != null && _miejsca.Remove(miejsce);
            }

            public Miejsce? ZnajdzMiejsce(int numer) =>
                _miejsca.FirstOrDefault(m => m.Numer == numer);

            public int ObliczLiczbeMiejsc() => _miejsca.Count;

            public override string ToString() =>
                $"Sala {Numer}, VIP: {(CzyVIP ? "tak" : "nie")}, miejsc: {_miejsca.Count}";
        }

        public class Miejsce
        {
            public int Numer { get; }
            public int Rzad { get; }
            public int Kolumna { get; }

            public Miejsce(int numer, int rzad, int kolumna)
            {
                if (numer <= 0 || rzad <= 0 || kolumna <= 0)
                    throw new ArgumentOutOfRangeException("Numer, rząd i kolumna muszą być dodatnie.");
                Numer = numer;
                Rzad = rzad;
                Kolumna = kolumna;
            }

            public override string ToString() => $"Miejsce {Numer} (rząd {Rzad}, kolumna {Kolumna})";
        }

        // =========================================================
        // SEANSE
        // =========================================================

        public class Seans
        {
            public int Id { get; }
            public DateTime DataIGodzina { get; set; }
            public Sala Sala { get; }
            public Film Film { get; }

            public Seans(int id, DateTime dataIGodzina, Sala sala, Film film)
            {
                if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
                Id = id;
                DataIGodzina = dataIGodzina;
                Sala = sala ?? throw new ArgumentNullException(nameof(sala));
                Film = film ?? throw new ArgumentNullException(nameof(film));
            }

            public bool SprawdzDostepnoscMiejsca(Miejsce miejsce, IEnumerable<Zamowienie> zamowienia)
            {
                ArgumentNullException.ThrowIfNull(miejsce);
                ArgumentNullException.ThrowIfNull(zamowienia);

                if (!Sala.Miejsca.Any(m => m.Numer == miejsce.Numer)) return false;

                return !zamowienia
                    .SelectMany(z => z.Bilety)
                    .Any(b => b.Seans.Id == Id &&
                              b.Miejsce.Numer == miejsce.Numer &&
                              b.Status == StatusBiletu.Aktywny);
            }

            public IEnumerable<Miejsce> ZnajdzWolneMiejsca(IEnumerable<Zamowienie> zamowienia) =>
                Sala.Miejsca.Where(m => SprawdzDostepnoscMiejsca(m, zamowienia));

            public override string ToString() =>
                $"Seans #{Id}: {Film.Tytul}, {DataIGodzina:g}, sala {Sala.Numer}";
        }

        // =========================================================
        // BILETY I ZAMOWIENIA
        // =========================================================

        public abstract class Bilet
        {
            public int Numer { get; }
            public Klient Klient { get; }
            public Miejsce Miejsce { get; }
            public Seans Seans { get; }
            public DateTime DataZakupu { get; }
            public StatusBiletu Status { get; private set; }

            protected Bilet(int numer, Klient klient, Miejsce miejsce, Seans seans)
            {
                if (numer <= 0) throw new ArgumentOutOfRangeException(nameof(numer));
                Numer = numer;
                Klient = klient ?? throw new ArgumentNullException(nameof(klient));
                Miejsce = miejsce ?? throw new ArgumentNullException(nameof(miejsce));
                Seans = seans ?? throw new ArgumentNullException(nameof(seans));

                if (!seans.Sala.Miejsca.Any(m => m.Numer == miejsce.Numer))
                    throw new ArgumentException("Miejsce nie należy do sali przypisanej do seansu.");

                DataZakupu = DateTime.Now;
                Status = StatusBiletu.Aktywny;
            }

            public abstract decimal ObliczCene();

            public void Anuluj() => Status = StatusBiletu.Anulowany;

            public override string ToString() =>
                $"Bilet #{Numer}: {Seans.Film.Tytul}, miejsce {Miejsce.Numer}, status: {Status}";
        }

        public class BiletNormalny : Bilet
        {
            public decimal CenaPodstawowa { get; }

            public BiletNormalny(int numer, Klient klient, Miejsce miejsce, Seans seans, decimal cena)
                : base(numer, klient, miejsce, seans)
            {
                if (cena < 0) throw new ArgumentOutOfRangeException(nameof(cena));
                CenaPodstawowa = cena;
            }

            public override decimal ObliczCene() => CenaPodstawowa * (1 - Klient.ObliczZnizke());
            public override string ToString() => $"Bilet normalny: {base.ToString()}, cena: {ObliczCene():C}";
        }

        public class BiletUlgowy : Bilet
        {
            public decimal CenaPodstawowa { get; }

            public BiletUlgowy(int numer, Klient klient, Miejsce miejsce, Seans seans, decimal cena)
                : base(numer, klient, miejsce, seans)
            {
                if (cena < 0) throw new ArgumentOutOfRangeException(nameof(cena));
                CenaPodstawowa = cena;
            }

            public override decimal ObliczCene() => CenaPodstawowa * 0.75m * (1 - Klient.ObliczZnizke());
            public override string ToString() => $"Bilet ulgowy: {base.ToString()}, cena: {ObliczCene():C}";
        }

        public class BiletVIP : Bilet
        {
            public decimal CenaPodstawowa { get; }

            public BiletVIP(int numer, Klient klient, Miejsce miejsce, Seans seans, decimal cena)
                : base(numer, klient, miejsce, seans)
            {
                if (!seans.Sala.CzyVIP)
                    throw new ArgumentException("Bilet VIP wymaga sali VIP.");
                if (cena < 0) throw new ArgumentOutOfRangeException(nameof(cena));
                CenaPodstawowa = cena;
            }

            public override decimal ObliczCene() => CenaPodstawowa * (1 - Klient.ObliczZnizke());
            public override string ToString() => $"Bilet VIP: {base.ToString()}, cena: {ObliczCene():C}";
        }

        public class Zamowienie
        {
            private readonly List<Bilet> _bilety = new();
            public int Numer { get; }
            public Klient Klient { get; }
            public IEnumerable<Bilet> Bilety => _bilety.AsReadOnly();
            public DateTime DataUtworzenia { get; }
            public bool CzyOplacone { get; private set; }
            public IPlatnosc? Platnosc { get; private set; }

            public Zamowienie(int numer, Klient klient)
            {
                if (numer <= 0) throw new ArgumentOutOfRangeException(nameof(numer));
                Numer = numer;
                Klient = klient ?? throw new ArgumentNullException(nameof(klient));
                DataUtworzenia = DateTime.Now;
            }

            public void DodajBilet(Bilet bilet)
            {
                ArgumentNullException.ThrowIfNull(bilet);
                if (CzyOplacone) throw new InvalidOperationException("Nie można zmieniać opłaconego zamówienia.");
                if (bilet.Klient.Id != Klient.Id)
                    throw new InvalidOperationException("Bilet musi być wystawiony na klienta zamówienia.");
                if (_bilety.Any(b => b.Seans.Id == bilet.Seans.Id && b.Miejsce.Numer == bilet.Miejsce.Numer))
                    throw new InvalidOperationException("To miejsce jest już dodane do zamówienia.");
                _bilety.Add(bilet);
            }

            public bool UsunBilet(int numer)
            {
                if (CzyOplacone) throw new InvalidOperationException("Nie można zmieniać opłaconego zamówienia.");
                Bilet? bilet = _bilety.FirstOrDefault(b => b.Numer == numer);
                if (bilet == null) return false;
                bilet.Anuluj();
                return _bilety.Remove(bilet);
            }

            public decimal ObliczLacznaCene() => _bilety.Sum(b => b.ObliczCene());

            public bool Oplac(IPlatnosc platnosc)
            {
                ArgumentNullException.ThrowIfNull(platnosc);
                if (CzyOplacone) throw new InvalidOperationException("Zamówienie jest już opłacone.");
                if (_bilety.Count == 0) throw new InvalidOperationException("Nie można opłacić pustego zamówienia.");

                bool wynik = platnosc.ZrealizujPlatnosc(ObliczLacznaCene());
                if (wynik)
                {
                    CzyOplacone = true;
                    Platnosc = platnosc;
                }
                return wynik;
            }

            public void Anuluj()
            {
                if (CzyOplacone) throw new InvalidOperationException("Opłaconego zamówienia nie można anulować w tym uproszczonym modelu.");
                foreach (Bilet bilet in _bilety) bilet.Anuluj();
                _bilety.Clear();
            }

            public override string ToString() =>
                $"Zamówienie #{Numer}, klient: {Klient.Imie} {Klient.Nazwisko}, biletów: {_bilety.Count}, suma: {ObliczLacznaCene():C}, opłacone: {(CzyOplacone ? "tak" : "nie")}";
        }

        // =========================================================
        // METODY PLATNOSCI
        // =========================================================

        public class PlatnoscGotowka : IPlatnosc
        {
            public decimal KwotaOtrzymana { get; set; }

            public PlatnoscGotowka(decimal kwotaOtrzymana)
            {
                if (kwotaOtrzymana < 0) throw new ArgumentOutOfRangeException(nameof(kwotaOtrzymana));
                KwotaOtrzymana = kwotaOtrzymana;
            }

            public bool ZrealizujPlatnosc(decimal kwota)
            {
                if (kwota < 0) throw new ArgumentOutOfRangeException(nameof(kwota));
                return KwotaOtrzymana >= kwota;
            }

            public decimal ObliczReszte(decimal kwota) =>
                KwotaOtrzymana >= kwota ? KwotaOtrzymana - kwota : 0;

            public override string ToString() => $"Płatność gotówką, otrzymano: {KwotaOtrzymana:C}";
        }

        public class PlatnoscKarta : IPlatnosc
        {
            public string NumerTransakcji { get; private set; }

            public PlatnoscKarta(string numerTransakcji)
            {
                NumerTransakcji = string.IsNullOrWhiteSpace(numerTransakcji)
                    ? Guid.NewGuid().ToString("N")
                    : numerTransakcji;
            }

            public bool ZrealizujPlatnosc(decimal kwota)
            {
                if (kwota < 0) throw new ArgumentOutOfRangeException(nameof(kwota));
                return true;
            }

            public override string ToString() => $"Płatność kartą, transakcja: {NumerTransakcji}";
        }

        public class PlatnoscVoucher : IPlatnosc
        {
            public string KodVouchera { get; }
            public decimal WartoscVouchera { get; }

            public PlatnoscVoucher(string kodVouchera, decimal wartoscVouchera)
            {
                KodVouchera = string.IsNullOrWhiteSpace(kodVouchera)
                    ? throw new ArgumentException("Kod vouchera jest wymagany.")
                    : kodVouchera;
                if (wartoscVouchera < 0) throw new ArgumentOutOfRangeException(nameof(wartoscVouchera));
                WartoscVouchera = wartoscVouchera;
            }

            public bool ZrealizujPlatnosc(decimal kwota)
            {
                if (kwota < 0) throw new ArgumentOutOfRangeException(nameof(kwota));
                return WartoscVouchera >= kwota;
            }

            public override string ToString() => $"Voucher {KodVouchera}, wartość: {WartoscVouchera:C}";
        }

        // =========================================================
        // METODY ROZSZERZAJĄCE
        // =========================================================

        public static class Rozszerzenia
        {
            public static bool CzyPelnoletni(this Klient klient)
            {
                return klient.ObliczWiek() >= 18;
            }
            public static IEnumerable<Seans> SeanseFilmu(
                this IEnumerable<Seans> seanse, Film film)
            {
                return seanse.Where(s => s.Film.Id == film.Id);
            }
            public static int LiczbaAktywnychBiletow(
                this Zamowienie zamowienie)
            {
                return zamowienie.Bilety.Count(b =>
                    b.Status == StatusBiletu.Aktywny);
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // =====================================================
            // 1. UTWORZENIE SIECI KIN I KINA
            // =====================================================

            Naglowek("TWORZENIE SIECI KIN");

            SiecCinema siec = new SiecCinema();

            Kino kino = new Kino(
                1, "Cinema City", "Częstochowa, Aleja NMP 1");

            siec.DodajKino(kino);

            Console.WriteLine(siec);
            Console.WriteLine(kino);


            // =====================================================
            // 2. TWORZENIE 15 KLIENTÓW
            // =====================================================

            Naglowek("KLIENCI");

            List<Klient> klienci = new List<Klient>
                {
                    new Klient(1, "Jan", "Kowalski", new DateTime(2015, 4, 12)),
                    new Klient(2, "Anna", "Nowak", new DateTime(1955, 8, 23)),
                    new Klient(3, "Piotr", "Wiśniewski", new DateTime(1998, 2, 15)),
                    new Klient(4, "Katarzyna", "Wójcik", new DateTime(2001, 7, 9)),
                    new Klient(5, "Michał", "Kowalczyk", new DateTime(1987, 11, 3)),
                    new Klient(6, "Aleksandra", "Kamińska", new DateTime(1995, 1, 20)),
                    new Klient(7, "Tomasz", "Lewandowski", new DateTime(1978, 6, 14)),
                    new Klient(8, "Natalia", "Zielińska", new DateTime(2017, 9, 27)),
                    new Klient(9, "Paweł", "Szymański", new DateTime(1990, 3, 5)),
                    new Klient(10, "Magdalena", "Woźniak", new DateTime(1960, 12, 18)),
                    new Klient(11, "Marcin", "Dąbrowski", new DateTime(1982, 5, 30)),
                    new Klient(12, "Julia", "Kozłowska", new DateTime(2018, 10, 11)),
                    new Klient(13, "Robert", "Jankowski", new DateTime(1970, 2, 8)),
                    new Klient(14, "Weronika", "Mazur", new DateTime(1999, 4, 16)),
                    new Klient(15, "Krzysztof", "Prawy", new DateTime(1985, 8, 2))
                };

            foreach (Klient klient in klienci)
            {
                kino.Klienci.Dodaj(klient);
            }

            kino.Klienci.Wyswietl();


            // =====================================================
            // 3. TWORZENIE 5 PRACOWNIKÓW
            // =====================================================

            Naglowek("PRACOWNICY");

            kino.Pracownicy.Dodaj(
                new Manager(1, "Adam", "Kowalski", 7000, 20));

            kino.Pracownicy.Dodaj(
                new Kasjer(2, "Anna", "Nowak", 30, 40,
                    Zmiana.Poranna, DateTime.Today.AddYears(1)));

            kino.Pracownicy.Dodaj(
                new Kasjer(3, "Piotr", "Wiśniewski", 32, 35,
                    Zmiana.Wieczorna, DateTime.Today.AddYears(1)));

            kino.Pracownicy.Dodaj(
                new Bileter(4, "Jan", "Kowalczyk", 28, 40,
                    Zmiana.Poludniowa));

            kino.Pracownicy.Dodaj(
                new Bileter(5, "Marek", "Wójcik", 27, 30,
                    Zmiana.Wieczorna));

            kino.Pracownicy.Wyswietl();

            Console.WriteLine("Łączne wynagrodzenia: " +
                kino.Pracownicy.ObliczLaczneWynagrodzenia());


            // =====================================================
            // 4. TWORZENIE 15 FILMÓW
            // =====================================================

            Naglowek("FILMY");

            List<Film> filmy = new List<Film>
{
            new Film(1, "Incepcja", "Sci-Fi", 13, 2010,
                TimeSpan.FromMinutes(148), "Christopher Nolan"),

            new Film(2, "Interstellar", "Sci-Fi", 12, 2014,
                TimeSpan.FromMinutes(169), "Christopher Nolan"),

            new Film(3, "Skazani na Shawshank", "Dramat", 16, 1994,
                TimeSpan.FromMinutes(142), "Frank Darabont"),

            new Film(4, "Ojciec chrzestny", "Gangsterski", 16, 1972,
                TimeSpan.FromMinutes(175), "Francis Ford Coppola"),

            new Film(5, "Pulp Fiction", "Kryminał", 18, 1994,
                TimeSpan.FromMinutes(154), "Quentin Tarantino"),

            new Film(6, "Matrix", "Sci-Fi", 15, 1999,
                TimeSpan.FromMinutes(136), "Lana i Lilly Wachowski"),

            new Film(7, "Gladiator", "Historyczny", 16, 2000,
                TimeSpan.FromMinutes(155), "Ridley Scott"),

            new Film(8, "Titanic", "Romans", 12, 1997,
                TimeSpan.FromMinutes(194), "James Cameron"),

            new Film(9, "Forrest Gump", "Dramat", 12, 1994,
                TimeSpan.FromMinutes(142), "Robert Zemeckis"),

            new Film(10, "Joker", "Psychologiczny", 15, 2019,
                TimeSpan.FromMinutes(122), "Todd Phillips"),

            new Film(11, "Avengers: Endgame", "Akcja", 12, 2019,
                TimeSpan.FromMinutes(181), "Anthony i Joe Russo"),

            new Film(12, "Coco", "Animacja", 0, 2017,
                TimeSpan.FromMinutes(105), "Lee Unkrich"),

            new Film(13, "Król Lew", "Animacja", 0, 1994,
                TimeSpan.FromMinutes(88), "Roger Allers i Rob Minkoff"),

            new Film(14, "Park Jurajski", "Przygodowy", 12, 1993,
                TimeSpan.FromMinutes(127), "Steven Spielberg"),

            new Film(15, "Oppenheimer", "Biograficzny", 15, 2023,
                TimeSpan.FromMinutes(180), "Christopher Nolan")
        };

            foreach (Film film in filmy)
            {
                kino.Repertuar.DodajFilm(film);
            }

            kino.Repertuar.WyswietlRepertuar();
            Console.WriteLine(kino.Repertuar);


            // =====================================================
            // 5. SALE I MIEJSCA
            // =====================================================

            Naglowek("SALE");

            List<Sala> sale = new List<Sala>();

            for (int i = 1; i <= 5; i++)
            {
                Sala sala = new Sala(i, i == 5);

                for (int j = 1; j <= 4; j++)
                {
                    sala.DodajMiejsce(
                        new Miejsce(j, (j - 1) / 2 + 1, (j - 1) % 2 + 1));
                }

                sale.Add(sala);
                kino.Sale.Dodaj(sala);
            }

            kino.Sale.Sale.ToList().ForEach(Console.WriteLine);


            // =====================================================
            // 6. REPERTUAR I SEANSE
            // =====================================================

            Naglowek("SEANSE");

            List<Seans> seanse = new List<Seans>();

            DateTime termin = DateTime.Today.AddDays(1).AddHours(16);

            for (int i = 0; i < 5; i++)
            {
                Seans seans = new Seans(
                    i + 1,
                    termin,
                    sale[i],
                    filmy[i]);

                seanse.Add(seans);
                kino.Seanse.Dodaj(seans);
            }

            kino.Seanse.Wyswietl();


            // =====================================================
            // 7. TWORZENIE 5 ZAMÓWIEŃ I 20 BILETÓW
            // =====================================================

            Naglowek("ZAMÓWIENIA I BILETY");

            List<Zamowienie> zamowienia = new List<Zamowienie>();

            int numerBiletu = 1;

            for (int i = 0; i < 5; i++)
            {
                Zamowienie zamowienie =
                    kino.Sprzedaz.UtworzZamowienie(klienci[i]);

                for (int j = 1; j <= 4; j++)
                {
                    Miejsce miejsce = sale[i].ZnajdzMiejsce(j)!;

                    Bilet bilet;

                    if (sale[i].CzyVIP)
                    {
                        bilet = new BiletVIP(
                            numerBiletu++, klienci[i], miejsce,
                            seanse[i], 50);
                    }
                    else if (j % 2 == 0)
                    {
                        bilet = new BiletUlgowy(
                            numerBiletu++, klienci[i], miejsce,
                            seanse[i], 30);
                    }
                    else
                    {
                        bilet = new BiletNormalny(
                            numerBiletu++, klienci[i], miejsce,
                            seanse[i], 40);
                    }

                    zamowienie.DodajBilet(bilet);
                }

                zamowienia.Add(zamowienie);
            }

            kino.Sprzedaz.WyswietlZamowienia();

            foreach (Zamowienie z in zamowienia)
            {
                Console.WriteLine("\n" + z);

                foreach (Bilet b in z.Bilety)
                    Console.WriteLine(b);
            }


            // =====================================================
            // 8. TESTOWANIE PŁATNOŚCI
            // =====================================================

            Naglowek("PŁATNOŚCI");

            // Gotówka

            PlatnoscGotowka gotowka = new PlatnoscGotowka(500);

            Console.WriteLine("Płatność gotówką: " +
                kino.Sprzedaz.OplacZamowienie(1, gotowka));

            Console.WriteLine("Reszta: " +
                gotowka.ObliczReszte(zamowienia[0].ObliczLacznaCene()));

            // Karta

            PlatnoscKarta karta = new PlatnoscKarta("TRANS001");

            Console.WriteLine("Płatność kartą: " +
                kino.Sprzedaz.OplacZamowienie(2, karta));

            // Voucher

            PlatnoscVoucher voucher =
                new PlatnoscVoucher("ABC123", 1000);

            Console.WriteLine("Płatność voucherem: " +
                kino.Sprzedaz.OplacZamowienie(3, voucher));

            // Nieudana płatność gotówką, następnie karta

            PlatnoscGotowka zaMalo = new PlatnoscGotowka(1);

            Console.WriteLine("Nieudana płatność: " +
                kino.Sprzedaz.OplacZamowienie(4, zaMalo));

            Console.WriteLine("Ponowna płatność kartą: " +
                kino.Sprzedaz.OplacZamowienie(4,
                    new PlatnoscKarta("TRANS002")));

            // Piąte zamówienie

            Console.WriteLine("Płatność piątego zamówienia: " +
                kino.Sprzedaz.OplacZamowienie(5,
                    new PlatnoscKarta("TRANS003")));


            // =====================================================
            // 9. TESTOWANIE KLIENTÓW I METOD ROZSZERZAJĄCYCH
            // =====================================================

            Naglowek("KLIENCI I METODY ROZSZERZAJĄCE");

            foreach (Klient klient in klienci)
            {
                Console.WriteLine(
                    $"{klient.Imie}: wiek {klient.ObliczWiek()}, " +
                    $"zniżka {klient.ObliczZnizke() * 100}%, " +
                    $"pełnoletni: {klient.CzyPelnoletni()}");
            }


            // =====================================================
            // 10. TESTOWANIE RECENZJI
            // =====================================================

            Naglowek("RECENZJE");

            Film filmRecenzowany = filmy[0];

            Recenzja r1 = new Recenzja(
                1, klienci[0], 5, "Świetny film!");

            Recenzja r2 = new Recenzja(
                2, klienci[1], 4, "Bardzo dobry film.");

            filmRecenzowany.DodajRecenzje(r1);
            filmRecenzowany.DodajRecenzje(r2);

            Console.WriteLine("Średnia ocen: " +
                filmRecenzowany.ObliczSredniaOcen());

            r1.EdytujRecenzje(3, "Film jest dobry.");

            Console.WriteLine("Średnia po edycji: " +
                filmRecenzowany.ObliczSredniaOcen());

            filmRecenzowany.UsunRecenzje(2);

            Console.WriteLine("Średnia po usunięciu: " +
                filmRecenzowany.ObliczSredniaOcen());


            // =====================================================
            // 11. TESTOWANIE SEANSÓW I DOSTĘPNOŚCI MIEJSC
            // =====================================================

            Naglowek("DOSTĘPNOŚĆ MIEJSC");

            foreach (Seans seans in seanse)
            {
                Console.WriteLine(seans);

                Console.WriteLine(
                    "Wolne miejsca: " +
                    seans.ZnajdzWolneMiejsca(kino.Sprzedaz.Zamowienia).Count());
            }

            Console.WriteLine("\nSeanse pierwszego filmu:");

            foreach (Seans s in kino.Seanse.Seanse.SeanseFilmu(filmy[0]))
                Console.WriteLine(s);


            // =====================================================
            // 12. TESTOWANIE LICZBY BILETÓW
            // =====================================================

            Naglowek("METODY ROZSZERZAJĄCE - ZAMÓWIENIA");

            foreach (Zamowienie z in zamowienia)
            {
                Console.WriteLine(
                    $"Zamówienie {z.Numer}: " +
                    $"aktywne bilety: {z.LiczbaAktywnychBiletow()}");
            }


            // =====================================================
            // 13. TESTOWANIE USUWANIA BILETU
            // =====================================================

            Naglowek("USUWANIE BILETU");

            // Dodajemy dodatkowe miejsce i bilet testowy

            Miejsce dodatkoweMiejsce = new Miejsce(5, 3, 1);
            sale[0].DodajMiejsce(dodatkoweMiejsce);

            Bilet biletTestowy = new BiletNormalny(
                numerBiletu++, klienci[0], dodatkoweMiejsce,
                seanse[0], 40);

            Zamowienie zamowienieTestowe =
                kino.Sprzedaz.UtworzZamowienie(klienci[0]);

            zamowienieTestowe.DodajBilet(biletTestowy);

            Console.WriteLine("Liczba biletów przed usunięciem: " +
                zamowienieTestowe.Bilety.Count());

            zamowienieTestowe.UsunBilet(biletTestowy.Numer);

            Console.WriteLine("Liczba biletów po usunięciu: " +
                zamowienieTestowe.Bilety.Count());

            Console.WriteLine("Status usuniętego biletu: " +
                biletTestowy.Status);


            // =====================================================
            // 14. TESTOWANIE WYSZUKIWANIA I USUWANIA
            // =====================================================

            Naglowek("WYSZUKIWANIE I USUWANIE");

            // Sieć kin

            Console.WriteLine(siec.ZnajdzKino(1));

            Kino kinoTestowe = new Kino(
                2, "Kino testowe", "Warszawa");

            siec.DodajKino(kinoTestowe);
            Console.WriteLine("Dodano drugie kino.");

            siec.WyswietlKina();

            siec.UsunKino(2);
            Console.WriteLine("Usunięto drugie kino.");

            // Pracownicy

            Console.WriteLine(kino.Pracownicy.Znajdz(1));

            kino.Pracownicy.Dodaj(
                new Bileter(99, "Test", "Pracownik", 25, 20,
                    Zmiana.Poranna));

            kino.Pracownicy.Usun(99);

            Console.WriteLine("Liczba pracowników: " +
                kino.Pracownicy.Pracownicy.Count());

            // Klienci

            Console.WriteLine(kino.Klienci.Znajdz(1));

            Klient klientTestowy = new Klient(
                99, "Test", "Klient", DateTime.Today.AddYears(-30));

            kino.Klienci.Dodaj(klientTestowy);
            kino.Klienci.Usun(99);

            Console.WriteLine("Liczba klientów: " +
                kino.Klienci.Klienci.Count());

            // Sale

            Console.WriteLine(kino.Sale.Znajdz(1));

            Sala salaTestowa = new Sala(99);

            kino.Sale.Dodaj(salaTestowa);
            kino.Sale.Usun(99);

            // Miejsca

            Console.WriteLine("Liczba miejsc: " +
                sale[0].ObliczLiczbeMiejsc());

            Console.WriteLine(sale[0].ZnajdzMiejsce(1));

            sale[0].UsunMiejsce(5);

            // Repertuar

            Console.WriteLine(kino.Repertuar.ZnajdzFilm(1));

            kino.Repertuar.UsunFilm(15);
            kino.Repertuar.DodajFilm(filmy[14]);

            // Pozycja repertuaru

            PozycjaRepertuaru pozycja =
                kino.Repertuar.ZnajdzFilm(1)!;

            pozycja.ZmienFilm(filmy[14]);

            Console.WriteLine(pozycja);

            pozycja.ZmienFilm(filmy[0]);

            // Seanse

            Console.WriteLine(kino.Seanse.Znajdz(1));

            // Sprawdzenie konfliktu terminu

            Seans konflikt = new Seans(
                100, termin, sale[0], filmy[5]);

            Console.WriteLine("Konflikt terminu: " +
                kino.Seanse.SprawdzKonfliktTerminu(konflikt));

            // Dodanie i usunięcie testowego seansu

            Sala sala6 = new Sala(6);

            Seans seansTestowy = new Seans(
                99, termin, sala6, filmy[14]);

            kino.Seanse.Dodaj(seansTestowy);

            kino.Seanse.Usun(99);

            // Zamówienia

            Console.WriteLine(kino.Sprzedaz.ZnajdzZamowienie(1));

            kino.Sprzedaz.WyswietlZamowienia();

            // Anulowanie pustego zamówienia

            Zamowienie anulowane =
                kino.Sprzedaz.UtworzZamowienie(klienci[6]);

            kino.Sprzedaz.AnulujZamowienie(anulowane.Numer);

            Console.WriteLine("Anulowano zamówienie: " +
                anulowane.Numer);


            // =====================================================
            // 15. PODSUMOWANIE
            // =====================================================

            Naglowek("PODSUMOWANIE");

            Console.WriteLine(siec);
            Console.WriteLine(kino);

            Console.WriteLine("Klienci: " +
                kino.Klienci.Klienci.Count());

            Console.WriteLine("Pracownicy: " +
                kino.Pracownicy.Pracownicy.Count());

            Console.WriteLine("Filmy w repertuarze: " +
                kino.Repertuar.Pozycje.Count());

            Console.WriteLine("Sale: " +
                kino.Sale.Sale.Count());

            Console.WriteLine("Seanse: " +
                kino.Seanse.Seanse.Count());

            Console.WriteLine("Zamówienia: " +
                kino.Sprzedaz.Zamowienia.Count());

            Console.WriteLine("\nKoniec testów.");
        }


        // =====================================================
        // METODA POMOCNICZA
        // =====================================================

        static void Naglowek(string tekst)
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine(tekst);
            Console.WriteLine("========================================");
        }
    }
}

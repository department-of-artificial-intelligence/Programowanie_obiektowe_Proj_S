using Wypozyczalnia.Logic;
using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Model;
using Wypozyczalnia.UI.ConsoleApp;

IRowerService rowerService = new RowerService();
ICennikService cennikService = new CennikService();
IWypozyczenieService wypozyczenieService = new WypozyczenieService(rowerService, cennikService);

var klient = new Klient("Anna", "anna@example.com");
var stacja = new Stacja("Gdynia Orłowo", "ul. Orłowska 1");

Rower miejski = new RowerMiejski("NS Bikes", 10m);
Rower elektryczny = new RowerElektryczny("E-Bike Pro", 15m);
stacja.Rowery.Add(miejski);
stacja.Rowery.Add(elektryczny);
stacja.Print();

var wypozyczenie = wypozyczenieService.Wypozycz(klient, elektryczny, DateTime.Now, DateTime.Now.AddHours(2));
elektryczny.Print();

wypozyczenieService.Zakoncz(wypozyczenie);
wypozyczenie.Print();
wypozyczenie.Platnosc.Print();

miejski.Status = StatusRoweru.WNaprawie;
try
{
    wypozyczenieService.Wypozycz(klient, miejski, DateTime.Now, DateTime.Now.AddHours(1));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Błąd: {ex.Message}");
}
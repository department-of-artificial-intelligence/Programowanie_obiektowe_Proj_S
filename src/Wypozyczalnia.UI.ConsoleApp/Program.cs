using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Wypozyczalnia.DAL;
using Wypozyczalnia.Logic;
using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Model;
using Wypozyczalnia.Utils;

// ----- kontener DI ---------
var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) => {
        var connectionString = context.Configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
        
        services.AddTransient<IRowerService, RowerService>();
        services.AddTransient<ICennikService, CennikService>();
        services.AddTransient<IWypozyczenieService, WypozyczenieService>();
        services.AddTransient<IStatystykiRowerowService, StatystykiRowerowService>();
        services.AddTransient<IStatystykiWypozyczenService, StatystykiWypozyczenService>();
    }).Build();


// --- migracja + dane startowe ----
using(var scope = host.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    if (!db.Rowery.Any()) {
        var stacjaOrlowo = new Stacja("Gdynia Orłowo", "ul. Orłowska 1");
        stacjaOrlowo.Rowery.Add(new RowerMiejski("NS Bikes", 10m));
        stacjaOrlowo.Rowery.Add(new RowerElektryczny("E-Bike Pro", 15m));
        db.Stacje.Add(stacjaOrlowo);
        db.Klienci.Add(new Klient("Anna", "anna@example.com"));
        db.SaveChanges();
    }

    Console.WriteLine($"W bazie jest {db.Rowery.Count()} rowerow i {db.Klienci.Count()} klientow");
}

var wypozyczenieService = host.Services.GetRequiredService<IWypozyczenieService>();
var statystykiRowerow = host.Services.GetRequiredService<IStatystykiRowerowService>();
var statystykiWypozyczen = host.Services.GetRequiredService<IStatystykiWypozyczenService>();

/*
// ------ dane testowe -----------
var anna = new Klient("Anna", "anna@example.com");
var piotr = new Klient("Piotr", "piotr@example.com");
var stacja = new Stacja("Gdynia Orłowo", "ul. Orłowska 1");

List<Rower> rowery = [
    new RowerMiejski("NS Bikes", 10m),
    new RowerMiejski("Kross Spade", 8m),
    new RowerMiejski("Romet", 6m),
    new RowerElektryczny("E-Bike Pro", 15m),
    new RowerElektryczny("Ecobike X", 20m),
];

stacja.Rowery.AddRange(rowery);
stacja.Print();
stacja.Rowery.Print();

List<Wypozyczenie> wypozyczenia = [
    wypozyczenieService.Wypozycz(anna, rowery[0], DateTime.Now.AddMinutes(-170), DateTime.Now.AddHours(1)),
    wypozyczenieService.Wypozycz(anna, rowery[3], DateTime.Now.AddMinutes(-100), DateTime.Now.AddHours(1)),
    wypozyczenieService.Wypozycz(piotr, rowery[4], DateTime.Now.AddMinutes(-50), DateTime.Now.AddHours(2)),
];

wypozyczenieService.Zakoncz(wypozyczenia[0]);
wypozyczenieService.Zakoncz(wypozyczenia[1]);
wypozyczenia.Print();

// LINQ PROSTE
Console.WriteLine("\n============ STATYSTYKI =============");
Console.WriteLine($"Dostepne rowery: {statystykiRowerow.LiczbaDostepnych(rowery)}");
Console.WriteLine($"Srednia cena / h: {statystykiRowerow.SredniaCenaZaGodzine(rowery)} zł");
Console.WriteLine($"Najdrozszy rower: {statystykiRowerow.NajdrozszyRower(rowery)?.Nazwa}");
var xKwota = 10m;
Console.WriteLine($"Dostepne do {xKwota} zl / h.");
statystykiRowerow.DostepneTanszeNiz(rowery, xKwota).Print();

// wypozyczenia - laczny przychod
Console.WriteLine($"Przychód: {statystykiWypozyczen.LacznyPrzychod(wypozyczenia)} zł");

// LINQ ZAAWANSOWANE
Console.WriteLine("\n=== RODZAJE ROWERÓW ===");
foreach (var s in statystykiRowerow.StatystykiTypow(rowery))
    Console.WriteLine(s);

Console.WriteLine("\n=== KLIENCI ===");
foreach (var s in statystykiWypozyczen.StatystykiKlientow(wypozyczenia))
    Console.WriteLine(s);



// sprawdzenie business logic
rowery[1].Status = StatusRoweru.WNaprawie;
try
{
    wypozyczenieService.Wypozycz(piotr, rowery[1], DateTime.Now, DateTime.Now.AddHours(1));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Błąd: {ex.Message}");
}

*/
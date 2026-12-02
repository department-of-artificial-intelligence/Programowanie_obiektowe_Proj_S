using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Wypozyczalnia.DAL;
using Wypozyczalnia.Logic;
using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Model;
using Wypozyczalnia.Utils;
using Wypozyczalnia.UI.ConsoleApp.Views;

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
        services.AddTransient<IKlientService, KlientService>();
        services.AddTransient<MainConsoleView>();
    }).Build();


// --- migracja + dane startowe ----
using(var scope = host.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    if (!db.Rowery.Any()) {
        var stacjaOrlowo = new Stacja("Gdynia Orłowo", "ul. Orłowska 1");
        stacjaOrlowo.Rowery.Add(new RowerMiejski("NS Bikes", 10m));
        stacjaOrlowo.Rowery.Add(new RowerMiejski("Kross Spade", 8m));
        stacjaOrlowo.Rowery.Add(new RowerMiejski("Romet", 6m));
        stacjaOrlowo.Rowery.Add(new RowerElektryczny("E-Bike Pro", 15m));
        stacjaOrlowo.Rowery.Add(new RowerElektryczny("Ecobike X", 20m));
        db.Stacje.Add(stacjaOrlowo);
        db.Klienci.Add(new Klient("Anna", "anna@example.com"));
        db.Klienci.Add(new Klient("Piotr", "piotr@example.com"));
        db.SaveChanges();
    }

    Console.WriteLine($"W bazie jest {db.Rowery.Count()} rowerow i {db.Klienci.Count()} klientow");
}

// ---------------------URUCHOMIENIE APLIKACJI-------------------------------
using var appScope = host.Services.CreateScope();
var widok = appScope.ServiceProvider.GetRequiredService<MainConsoleView>();
widok.Uruchom();
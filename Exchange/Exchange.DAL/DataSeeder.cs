using Exchange.Model.DataModels;

namespace Exchange.DAL;

public static class DataSeeder {
    public static void Seed(AppDbContext context) {
        if (context.Networks.Any())
            return;

        var (network, rates, customers, _) = Create();

        context.Networks.Add(network);
        context.Rates.AddRange(rates);
        context.Customers.AddRange(customers);
        context.SaveChanges();
    }

    public static (Network Network, List<ExchangeRate> Rates,
        List<Customer> Customers, Currency BaseCurrency) Create() {
        var pln = new Currency { Code = "PLN", Name = "Złoty", Symbol = "zł" };
        var eur = new Currency { Code = "EUR", Name = "Euro", Symbol = "€" };
        var usd = new Currency { Code = "USD", Name = "Dolar amerykański", Symbol = "$" };

        var network = new Network { Name = "Kantor24", NIP = "1234567890" };

        var czestochowa = CreateBranch(network, "ul. Dąbrowskiego 59", "Częstochowa",
            (pln, 50000m), (eur, 5000m), (usd, 5000m));

        var krakow = CreateBranch(network, "ul. Mariacka 1", "Kraków",
            (pln, 40000), (eur, 3000), (usd, 3500));


        czestochowa.Employees.Add(new Cashier {
            FirstName = "Anna",
            LastName = "Kowalska",
            Email = "anna@kantor24.pl",
            Branch = czestochowa
        });

        czestochowa.Employees.Add(new BranchManager {
            FirstName = "Piotr",
            LastName = "Lisiński",
            Email = "piotr@kantor24.pl",
            Branch = czestochowa
        });

        krakow.Employees.Add(new Cashier {
            FirstName = "Marek",
            LastName = "Skory",
            Email = "marek@kantor24.pl",
            Branch = krakow
        });

        network.Administrators.Add(new NetworkAdmin {
            FirstName = "Jerzy",
            LastName = "Lis",
            Email = "jerzy@kantor24.pl"
        });

        var rates = new List<ExchangeRate> {
            new() { Currency = eur, BuyRate = 4.25m, SellRate = 4.35m,
                    EffectiveDate = DateTime.Today, IsActive = true },
            new() { Currency = usd, BuyRate = 3.95m, SellRate = 4.05m,
                    EffectiveDate = DateTime.Today, IsActive = true }
        };

        return (network, rates, new List<Customer>(), pln);
    }

    private static Branch CreateBranch(Network network, string address, string city, params (Currency Currency, decimal Amount)[] cash) {
        var branch = new Branch {
            Address = address,
            City = city,
            Network = network
        };

        foreach(var (currency, amount) in cash) {
            branch.CashRegister.Balances.Add(new CashBalance {
                Currency = currency,
                Amount = amount
            });
        }

        network.Branches.Add(branch);
        return branch;
    }
}

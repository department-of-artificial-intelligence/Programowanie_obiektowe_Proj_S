using Microsoft.Extensions.DependencyInjection;
using Project.DAL;
using Project.Models.ENUMS;
using Project.Services.Abstractions.Orders;
using Project.Services.Abstractions.Person;
using Project.Services.Abstractions.Pizzeria;
using Project.Services.Abstractions.Products;

namespace Project.ConsoleApp
{
    public static class SeedData
    {
        public static void Seed(IServiceProvider services, PizzeriaDbContext context)
        {
            var chainService = services.GetRequiredService<IPizzaChainService>();
            var addressService = services.GetRequiredService<IAddressService>();
            var branchService = services.GetRequiredService<IBranchService>();
            var ingredientService = services.GetRequiredService<IIngredientService>();
            var standardPizzaService = services.GetRequiredService<IStandardPizzaService>();
            var customizedPizzaService = services.GetRequiredService<ICustomizedPizzaService>();
            var drinkService = services.GetRequiredService<IDrinkService>();
            var contactService = services.GetRequiredService<IContactInfoService>();
            var managerService = services.GetRequiredService<IManagerService>();
            var waiterService = services.GetRequiredService<IWaiterService>();
            var cashierService = services.GetRequiredService<ICashierService>();
            var cookService = services.GetRequiredService<ICookService>();
            var guestService = services.GetRequiredService<IGuestCustomerService>();
            var onlineCustomerService = services.GetRequiredService<IOnlineCustomerService>();
            var localOrderService = services.GetRequiredService<ILocalOrderService>();
            var onlineOrderService = services.GetRequiredService<IOnlineOrderService>();

            Console.WriteLine("===== 1. Tworzenie sieci =====");
            var chain = chainService.Create("Pizzeria Mario");
            context.PizzaChains.Add(chain);
            context.SaveChanges();
            Console.WriteLine($"Utworzono siec: {chain.Name}");

            Console.WriteLine();
            Console.WriteLine("===== 2. Dodawanie skladnikow =====");
            var dough = ingredientService.Create("Ciasto", 5.00m, IngredientCategory.Dough);
            var tomatoSauce = ingredientService.Create("Sos pomidorowy", 3.00m, IngredientCategory.Sauce);
            var mozzarella = ingredientService.Create("Mozzarella", 4.00m, IngredientCategory.Cheese);
            var ham = ingredientService.Create("Szynka", 5.00m, IngredientCategory.Meat);
            var salami = ingredientService.Create("Salami", 5.50m, IngredientCategory.Meat);
            var mushrooms = ingredientService.Create("Pieczarki", 3.00m, IngredientCategory.Vegetable);
            var oregano = ingredientService.Create("Oregano", 1.00m, IngredientCategory.Herb);

            chainService.AddIngredient(chain, dough);
            chainService.AddIngredient(chain, tomatoSauce);
            chainService.AddIngredient(chain, mozzarella);
            chainService.AddIngredient(chain, ham);
            chainService.AddIngredient(chain, salami);
            chainService.AddIngredient(chain, mushrooms);
            chainService.AddIngredient(chain, oregano);
            context.SaveChanges();

            foreach (var ingredient in chain.Ingredients)
                Console.WriteLine($"Dodano skladnik: {ingredient.IngredientName} ({ingredient.Category}) - {ingredient.IngredientPrice} zl");

            Console.WriteLine();
            Console.WriteLine("===== 3. Dodawanie produktow do menu =====");
            var margherita = standardPizzaService.Create("Margherita", new[] { dough, tomatoSauce, mozzarella, oregano });
            var capricciosa = standardPizzaService.Create("Capricciosa", new[] { dough, tomatoSauce, mozzarella, ham, mushrooms });
            var salamiPizza = standardPizzaService.Create("Salami", new[] { dough, tomatoSauce, mozzarella, salami });
            var cola = drinkService.Create("Cola", 7.00m, 0.5);
            var water = drinkService.Create("Woda", 4.50m, 0.5);

            chainService.AddProduct(chain, margherita);
            chainService.AddProduct(chain, capricciosa);
            chainService.AddProduct(chain, salamiPizza);
            chainService.AddProduct(chain, cola);
            chainService.AddProduct(chain, water);
            context.SaveChanges();

            foreach (var product in chain.Products)
                Console.WriteLine($"Dodano do menu: {product.ProductName} - {product.ProductPrice} zl");

            Console.WriteLine();
            Console.WriteLine("Proba dodania pizzy bez ciasta:");
            try
            {
                standardPizzaService.Create("Pizza bez ciasta", new[] { tomatoSauce, mozzarella });
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  Blad: {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine("===== 4. Tworzenie oddzialow i zatrudnianie pracownikow =====");
            var anna = managerService.Create(contactService.Create("Anna", "Nowak", "500100200", "anna.nowak@mario.pl"), new DateOnly(2015, 3, 1), 7000m);
            var krakow = branchService.Create(addressService.Create("Krakow", "Florianska", "10"), anna);
            chainService.AddBranch(chain, krakow);
            Console.WriteLine($"Dodano oddzial: {krakow.Address}, manager: {anna.FullName}");

            var jan = waiterService.Create(contactService.Create("Jan", "Kowalski", "500100201", "jan.kowalski@mario.pl"), new DateOnly(2020, 5, 10), 4200m);
            var ewa = cashierService.Create(contactService.Create("Ewa", "Wisniewska", "500100202", "ewa.wisniewska@mario.pl"), new DateOnly(2022, 9, 1), 4000m);
            var piotr = cookService.Create(contactService.Create("Piotr", "Zielinski", "500100203", "piotr.zielinski@mario.pl"), new DateOnly(2018, 1, 15), 5000m);
            var marek = cookService.Create(contactService.Create("Marek", "Krol", "500100204", "marek.krol@mario.pl"), new DateOnly(2024, 3, 1), 4500m);

            branchService.Hire(krakow, jan);
            branchService.Hire(krakow, ewa);
            branchService.Hire(krakow, piotr);
            branchService.Hire(krakow, marek);

            var tomasz = managerService.Create(contactService.Create("Tomasz", "Lewandowski", "600200300", "tomasz.lewandowski@mario.pl"), new DateOnly(2019, 4, 1), 6500m);
            var warszawa = branchService.Create(addressService.Create("Warszawa", "Marszalkowska", "5"), tomasz);
            chainService.AddBranch(chain, warszawa);
            Console.WriteLine($"Dodano oddzial: {warszawa.Address}, manager: {tomasz.FullName}");

            var ola = waiterService.Create(contactService.Create("Ola", "Wojcik", "600200301", "ola.wojcik@mario.pl"), new DateOnly(2023, 2, 1), 4100m);
            var kamil = cookService.Create(contactService.Create("Kamil", "Kaminski", "600200302", "kamil.kaminski@mario.pl"), new DateOnly(2021, 6, 1), 4800m);

            branchService.Hire(warszawa, ola);
            branchService.Hire(warszawa, kamil);
            context.SaveChanges();

            foreach (var branch in chain.Branches)
            {
                Console.WriteLine($"Pracownicy oddzialu {branch.Address.City}:");
                foreach (var employee in branch.Employees)
                    Console.WriteLine($"  Zatrudniono: {employee.Position} {employee.FullName}, pensja {employee.CalculateMonthlySalary()} zl");
            }

            Console.WriteLine();
            Console.WriteLine("Proba zatrudnienia managera jak zwyklego pracownika:");
            try
            {
                branchService.Hire(krakow, tomasz);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  Blad: {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine("===== 5. Zwalnianie pracownika =====");
            branchService.Fire(krakow, marek);
            context.SaveChanges();
            Console.WriteLine($"Zwolniono: {marek.Position} {marek.FullName} z oddzialu {krakow.Address.City}");
            Console.WriteLine($"Liczba pracownikow w {krakow.Address.City}: {krakow.Employees.Count}");

            Console.WriteLine();
            Console.WriteLine("===== 6. Napiwki i premie =====");
            waiterService.AddTip(jan, 35m);
            Console.WriteLine($"{jan.FullName} dostal napiwek 35 zl, razem napiwkow: {jan.TipsTotal} zl");
            cashierService.AddTip(ewa, 15m);
            Console.WriteLine($"{ewa.FullName} dostala napiwek 15 zl, razem napiwkow: {ewa.TipsTotal} zl");
            managerService.GrantBonus(anna, piotr, 300m);
            Console.WriteLine($"{anna.FullName} przyznala premie 300 zl dla {piotr.FullName}, nowa pensja: {piotr.CalculateMonthlySalary()} zl");
            context.SaveChanges();

            Console.WriteLine();
            Console.WriteLine("===== 7. Zamowienia =====");
            var order1 = localOrderService.Create(guestService.Create(), jan, ServiceType.DineIn);
            localOrderService.AddItem(order1, margherita, 2);
            localOrderService.AddItem(order1, cola);
            branchService.AddOrder(krakow, order1);
            context.SaveChanges();
            Console.WriteLine($"Zamowienie lokalne (przyjal {jan.FullName}): 2 x Margherita, 1 x Cola = {order1.TotalPrice} zl, status: {order1.Status}");

            localOrderService.StartProduction(order1);
            Console.WriteLine($"  Zmiana statusu: {order1.Status}");
            localOrderService.Ready(order1);
            Console.WriteLine($"  Zmiana statusu: {order1.Status}");
            localOrderService.PickedUp(order1);
            Console.WriteLine($"  Zmiana statusu: {order1.Status}");
            context.SaveChanges();

            var myCapricciosa = customizedPizzaService.Create(capricciosa, new[] { salami }, new[] { mushrooms });
            Console.WriteLine();
            Console.WriteLine($"Pizza z modyfikacja: {customizedPizzaService.GetDescription(myCapricciosa)} - {myCapricciosa.ProductPrice} zl");

            var order2 = localOrderService.Create(guestService.Create(), ewa, ServiceType.Takeaway);
            localOrderService.AddItem(order2, myCapricciosa);
            localOrderService.AddItem(order2, water);
            localOrderService.StartProduction(order2);
            branchService.AddOrder(krakow, order2);
            context.SaveChanges();
            Console.WriteLine($"Zamowienie na wynos (przyjela {ewa.FullName}) = {order2.TotalPrice} zl, status: {order2.Status}");

            Console.WriteLine();
            var marta = onlineCustomerService.Create(contactService.Create("Marta", "Dabrowska", "700300400", "marta@gmail.com"));
            var order3 = onlineOrderService.Create(marta, DateTime.Now.AddHours(1));
            onlineOrderService.AddItem(order3, salamiPizza);
            onlineOrderService.AddItem(order3, water, 2);
            branchService.AddOrder(krakow, order3);
            context.SaveChanges();
            Console.WriteLine($"Zamowienie online ({marta.DisplayName}), rabat {order3.Discount * 100}%: przed rabatem {order3.Subtotal} zl, po rabacie {order3.TotalPrice} zl");

            Console.WriteLine();
            var order4 = localOrderService.Create(guestService.Create(), ola, ServiceType.DineIn);
            localOrderService.AddItem(order4, capricciosa);
            localOrderService.AddItem(order4, cola, 2);
            localOrderService.StartProduction(order4);
            localOrderService.Ready(order4);
            localOrderService.PickedUp(order4);
            branchService.AddOrder(warszawa, order4);
            context.SaveChanges();
            Console.WriteLine($"Zamowienie lokalne w Warszawie (przyjela {ola.FullName}) = {order4.TotalPrice} zl, status: {order4.Status}");

            var order5 = localOrderService.Create(guestService.Create(), ola, ServiceType.Takeaway);
            localOrderService.AddItem(order5, margherita);
            branchService.AddOrder(warszawa, order5);
            localOrderService.Cancel(order5);
            context.SaveChanges();
            Console.WriteLine($"Zamowienie na wynos w Warszawie = {order5.TotalPrice} zl, status: {order5.Status} (klient zrezygnowal)");

            Console.WriteLine();
            Console.WriteLine("Proba odebrania anulowanego zamowienia:");
            try
            {
                localOrderService.PickedUp(order5);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  Blad: {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine("Wszystkie dane zostaly zapisane w bazie.");
        }
    }
}
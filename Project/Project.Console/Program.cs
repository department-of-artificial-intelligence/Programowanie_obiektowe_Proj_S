using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Project.DAL;
using Project.Model;
using Project.Model.DataModels;
using Project.Services.DTOs;
using Project.Services.Interfaces;
using Project.Services.Services;

using var host = Host.CreateDefaultBuilder()
    .ConfigureLogging(logging => logging.SetMinimumLevel(LogLevel.Warning))
    .ConfigureServices((context, services) =>
    {
        services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(
            context.Configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<IDishIngridientService, DishIngridientService>();
        services.AddScoped<IDishService, DishService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IIngridientService, IngridientService>();
        services.AddScoped<IOrderService, OrderServices>();
        services.AddScoped<IRestaurantChainService, RestaurantChainService>();
        services.AddScoped<IRestaurantService, RestaurantService>();
        services.AddScoped<IStockItemService, StockItemService>();
        services.AddScoped<IStorageService, StorageServices>();
        services.AddScoped<ICustomerService, CustomerService>();
    }).Build();

try
{
    int? currentRestaurantId = null;
    using (var scope = host.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        currentRestaurantId = await db.Restaurants.OrderBy(r => r.Id)
            .Select(r => (int?)r.Id).FirstOrDefaultAsync();
    }

    while (true)
    {
        Console.Clear();
        using (var scope = host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var restaurant = await db.Restaurants.AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == currentRestaurantId);
            Console.WriteLine("=== SYSTEM ZARZĄDZANIA RESTAURACJAMI ===");
            Console.WriteLine($"Restauracja: {restaurant?.Name ?? "Nie wybrano"}\n");
        }
        var section = Menu("1. Zarządzanie restauracjami", "2. Zarządzanie pracownikami",
            "3. Zarządzanie menu", "4. Zarządzanie magazynem", "5. Obsługa zamówień",
            "6. Zarządzanie klientami", "0. Wyjście");
        if (section == "0") return;
        if (!int.TryParse(section, out int number) || number < 1 || number > 6) continue;

        while (true)
        {
            Console.Clear();
            using var scope = host.Services.CreateScope();
            var p = scope.ServiceProvider;
            var db = p.GetRequiredService<ApplicationDbContext>();
            var chainService = p.GetRequiredService<IRestaurantChainService>();
            var cityService = p.GetRequiredService<ICityService>();
            var restaurantService = p.GetRequiredService<IRestaurantService>();
            var employeeService = p.GetRequiredService<IEmployeeService>();
            var dishService = p.GetRequiredService<IDishService>();
            var recipeService = p.GetRequiredService<IDishIngridientService>();
            var ingredientService = p.GetRequiredService<IIngridientService>();
            var storageService = p.GetRequiredService<IStorageService>();
            var stockService = p.GetRequiredService<IStockItemService>();
            var orderService = p.GetRequiredService<IOrderService>();
            var customerService = p.GetRequiredService<ICustomerService>();
            try
            {
                var r = await db.Restaurants.Include(x => x.Manager).Include(x => x.Storage)
                    .FirstOrDefaultAsync(x => x.Id == currentRestaurantId);
                if ((section is "2" or "3" or "4" or "5") && r == null)
                {
                    Console.WriteLine("Najpierw wybierz restaurację."); Pause(); break;
                }
                Console.WriteLine($"Restauracja: {r?.Name ?? "Nie wybrano"}\n");
                string choice;
                switch (section)
                {
                    case "1":
                        Console.WriteLine("=== ZARZĄDZANIE RESTAURACJAMI ===");
                        choice = Menu("1. Dodaj miasto", "2. Wyświetl miasta", "3. Dodaj restaurację",
                            "4. Wyświetl restauracje", "5. Wybierz restaurację", "6. Dodaj sieć", "7. Usuń restaurację", "0. Powrót");
                        if (choice == "0") break;
                        switch (choice)
                        {
                            case "1":
                                foreach (var c in await db.RestaurantChains.ToListAsync()) Console.WriteLine($"{c.Id}. {c.Name}");
                                int chainId = Int("ID sieci");
                                if (!await db.RestaurantChains.AnyAsync(c => c.Id == chainId)) throw new InvalidOperationException("Nie znaleziono sieci restauracji.");
                                await chainService.AddCity(chainId, new CreateCityDto { Name = Read("Nazwa miasta") });
                                break;
                            case "2":
                                foreach (var c in await db.Cities.Include(x => x.Restaurants).ToListAsync())
                                    Console.WriteLine($"{c.Id}. {c.Name} | Restauracje: {c.Restaurants.Count}");
                                break;
                            case "3":
                                {
                                    foreach (var c in await db.Cities.ToListAsync()) Console.WriteLine($"{c.Id}. {c.Name}");
                                    int cityId = Int("ID miasta");
                                    if (!await db.Cities.AnyAsync(c => c.Id == cityId)) throw new InvalidOperationException("Nie znaleziono miasta.");
                                    var dto = new CreateRestaurantDto { Name = Read("Nazwa"), Adress = Read("Adres"), Phone = Read("Telefon"), MaxCapacity = Positive("Pojemność magazynu") };
                                    var manager = new CreateEmployeeDto { FirstName = Read("Imię kierownika"), LastName = Read("Nazwisko kierownika"), Position = "Manager", Salary = Positive("Wynagrodzenie") }.Adapt<Employee>();
                                    await using var tx = await db.Database.BeginTransactionAsync();
                                    db.Employees.Add(manager); await db.SaveChangesAsync();
                                    dto.ManagerId = manager.Id;
                                    await cityService.AddRestaurant(cityId, dto);
                                    await tx.CommitAsync();
                                    Console.WriteLine("Dodano restaurację."); break;
                                }
                            case "4":
                            case "5":
                            case "7":
                                foreach (var c in await db.Cities.Include(x => x.Restaurants).ToListAsync())
                                    foreach (var item in c.Restaurants) Console.WriteLine($"{item.Id}. {item.Name} | {c.Name} | {item.Adress}");
                                if (choice == "5")
                                {
                                    int id = Int("ID restauracji");
                                    if (!await db.Restaurants.AnyAsync(x => x.Id == id)) throw new InvalidOperationException("Nie znaleziono restauracji");
                                    currentRestaurantId = id;
                                }
                                if (choice == "7")
                                {
                                    int city = Int("ID miasta"), id = Int("ID restauracji");
                                    if (!await db.Cities.AnyAsync(c => c.Id == city && c.Restaurants.Any(r => r.Id == id))) throw new InvalidOperationException("Nie znaleziono restauracji w podanym mieście.");
                                    await cityService.RemoveRestaurant(city, id);
                                    if (currentRestaurantId == id) currentRestaurantId = null;
                                }
                                break;
                            case "6": db.RestaurantChains.Add(new RestaurantChain(Read("Nazwa sieci"))); await db.SaveChangesAsync(); break;
                        }
                        break;
                    case "2":
                        Console.WriteLine("=== ZARZĄDZANIE PRACOWNIKAMI ===");
                        choice = Menu("1. Dodaj pracownika", "2. Wyświetl pracowników", "3. Usuń pracownika", "4. Zmień stanowisko", "0. Powrót");
                        if (choice == "0") break;
                        await db.Entry(r!).Collection(x => x.Employees).LoadAsync();
                        switch (choice)
                        {
                            case "1": await restaurantService.AddEmployee(r!.Id, new CreateEmployeeDto { FirstName = Read("Imię"), LastName = Read("Nazwisko"), Position = Read("Stanowisko"), Salary = Positive("Wynagrodzenie") }); break;
                            case "2":
                                if (r!.Manager != null) Console.WriteLine($"Kierownik: {r.Manager.Id}. {r.Manager.FirstName} {r.Manager.LastName} | {r.Manager.Salary:F2} PLN");
                                foreach (var e in r.Employees.Where(e => e.Id != r.Manager?.Id)) Console.WriteLine($"{e.Id}. {e.FirstName} {e.LastName} | {e.Position} | {e.Salary:F2} PLN");
                                if (!r.Employees.Any(e => e.Id != r.Manager?.Id)) Console.WriteLine("Brak pozostałych pracowników.");
                                break;
                            case "3":
                                string first = Read("Imię"), last = Read("Nazwisko");
                                if (r!.Manager?.FirstName == first && r.Manager.LastName == last) throw new InvalidOperationException("Nie można usunąć kierownika");
                                Console.WriteLine(await restaurantService.RemoveEmployee(r.Id, first, last) ? "Usunięto pracownika." : "Nie znaleziono pracownika."); break;
                            case "4":
                                int id = Int("ID pracownika");
                                if (!r!.Employees.Any(e => e.Id == id) || r.Manager?.Id == id) throw new InvalidOperationException("Nie znaleziono pracownika w wybranej restauracji lub wybrano kierownika.");
                                await employeeService.ChangePosition(id, Read("Stanowisko")); break;
                        }
                        break;
                    case "3":
                        Console.WriteLine("=== ZARZĄDZANIE MENU ===");
                        choice = Menu("1. Dodaj danie", "2. Wyświetl wszystkie dania", "3. Wyświetl dostępne dania", "4. Dodaj składnik do dania", "5. Wyświetl składniki dania", "6. Zmień ilość składnika", "7. Zmień cenę dania", "0. Powrót");
                        if (choice == "0") break;
                        if (choice == "1") await restaurantService.AddDish(r!.Id, new CreateDishDto { Name = Read("Nazwa"), Description = Read("Opis"), Price = Positive("Cena"), PortionSize = Read("Wielkość porcji"), IsAvailable = true });
                        else
                        {
                            var dishes = choice == "3" ? await restaurantService.GetAvailableDishes(r!.Id) : await restaurantService.GetAllDishes(r!.Id);
                            foreach (var d in dishes) Console.WriteLine($"{d.Id}. {d.Name} | {d.Price:F2} PLN | {(d.IsAvailable ? "Dostępne" : "Niedostępne")}");
                            if (choice is "4" or "5" or "6" or "7")
                            {
                                int id = Int("ID dania");
                                if (!dishes.Any(d => d.Id == id)) throw new InvalidOperationException("Nie znaleziono dania");
                                var dish = await db.Dishs.Include(d => d.Ingridients).ThenInclude(i => i.Ingridient).FirstAsync(d => d.Id == id);
                                if (choice == "4")
                                {
                                    foreach (var i in await db.Ingridients.ToListAsync()) Console.WriteLine($"{i.Id}. {i.Name}");
                                    int ingredientId = Int("ID składnika");
                                    if (!await db.Ingridients.AnyAsync(i => i.Id == ingredientId)) throw new InvalidOperationException("Nie znaleziono składnika.");
                                    decimal quantity = Positive("Ilość");
                                    var existing = dish.Ingridients.FirstOrDefault(i => i.Ingridient.Id == ingredientId);
                                    if (existing == null) await dishService.AddIngredient(id, new CreateDishIngridientDto { IngridientId = ingredientId, Quantity = quantity });
                                    else await recipeService.ChangeQuantity(existing.Id, existing.Quantity + quantity);
                                }
                                if (choice is "5" or "6")
                                {
                                    foreach (var i in dish.Ingridients) Console.WriteLine($"{i.Id}. {i.Ingridient.Name} | {i.Quantity} {i.Ingridient.Unit}");
                                    if (choice == "6") { int itemId = Int("ID pozycji"); if (!dish.Ingridients.Any(i => i.Id == itemId)) throw new InvalidOperationException("Nie znaleziono składnika w przepisie wybranego dania."); await recipeService.ChangeQuantity(itemId, Positive("Nowa ilość")); }
                                }
                                if (choice == "7") await dishService.ChangePrice(id, Positive("Cena"));
                            }
                        }
                        break;
                    case "4":
                        Console.WriteLine("=== ZARZĄDZANIE MAGAZYNEM ===");
                        choice = Menu("1. Utwórz składnik", "2. Wyświetl wszystkie składniki", "3. Dodaj składnik do magazynu", "4. Pobierz składnik z magazynu", "5. Wyświetl stan magazynu", "6. Wyświetl niskie stany magazynowe", "7. Wyświetl wartość magazynu", "0. Powrót");
                        if (choice == "0") break;
                        int storageId = r!.Storage.Id;
                        switch (choice)
                        {
                            case "1": await ingredientService.AddIngridient(new CreateIngridientDto { Name = Read("Nazwa"), Unit = Read("Jednostka"), UnitPrice = Positive("Cena") }); break;
                            case "2":
                            case "3":
                                foreach (var i in await db.Ingridients.ToListAsync()) Console.WriteLine($"{i.Id}. {i.Name} | {i.UnitPrice:F2} PLN/{i.Unit}");
                                if (choice == "3")
                                {
                                    int ingredientId = Int("ID składnika");
                                    if (!await db.Ingridients.AnyAsync(i => i.Id == ingredientId)) throw new InvalidOperationException("Nie znaleziono składnika.");
                                    await storageService.AddStock(storageId, ingredientId, Positive("Ilość"));
                                }
                                break;
                            case "4":
                            case "5":
                                var storage = await db.Storages.Include(s => s.StockItems).ThenInclude(i => i.Ingridient).FirstAsync(s => s.Id == storageId);
                                foreach (var i in storage.StockItems) Console.WriteLine($"{i.Id}. {i.Ingridient.Name} | {i.Quantity} {i.Ingridient.Unit}");
                                if (choice == "4") { int id = Int("ID pozycji magazynu"); if (!storage.StockItems.Any(i => i.Id == id)) throw new InvalidOperationException("Nie znaleziono pozycji w magazynie wybranej restauracji."); await stockService.Decrease(id, Positive("Ilość")); }
                                break;
                            case "6":
                                var low = await storageService.GetLowStockItems(storageId);
                                foreach (var i in low) Console.WriteLine($"{i.Ingridient.Name} | {i.Quantity}");
                                if (low.Count == 0) Console.WriteLine("Brak niskich stanów magazynowych."); break;
                            case "7": Console.WriteLine($"Wartość: {await storageService.GetStockValue(storageId):F2} PLN"); break;
                        }
                        break;
                    case "5":
                        Console.WriteLine("=== OBSŁUGA ZAMÓWIEŃ ===");
                        choice = Menu("1. Utwórz zamówienie", "2. Wyświetl zamówienia", "3. Dodaj danie do zamówienia", "4. Usuń danie z zamówienia", "5. Wyświetl szczegóły zamówienia", "6. Zrealizuj zamówienie", "7. Anuluj zamówienie", "0. Powrót");
                        if (choice == "0") break;
                        if (choice == "1")
                        {
                            foreach (var c in await db.Customers.ToListAsync()) Console.WriteLine($"{c.Id}. {c.FullName}");
                            var customer = await db.Customers.FindAsync(Int("ID klienta")) ?? throw new InvalidOperationException("Nie znaleziono klienta");
                            var order = new Order(0, DateTime.Now, OrderStatus.InProgress, [], customer, r!, Positive("Ustalona cena zamówienia"));
                            db.Orders.Add(order); await db.SaveChangesAsync(); Console.WriteLine($"Utworzono zamówienie nr {order.Id}.");
                        }
                        else
                        {
                            var orders = await db.Orders.Where(o => o.Place.Id == r!.Id).Include(o => o.Customer).Include(o => o.Items).ThenInclude(i => i.Dish).ToListAsync();
                            foreach (var o in orders) Console.WriteLine($"{o.Id}. {o.Customer.FullName} | {o.Status} | {(o.Status == OrderStatus.Done ? o.Price : o.Items.Sum(i => i.GetLineTotal())):F2} PLN");
                            if (choice is "3" or "4" or "5" or "6" or "7")
                            {
                                int id = Int("ID zamówienia");
                                var order = orders.FirstOrDefault(o => o.Id == id) ?? throw new InvalidOperationException("Nie znaleziono zamówienia");
                                switch (choice)
                                {
                                    case "3":
                                        var dishes = await restaurantService.GetAvailableDishes(r!.Id);
                                        foreach (var d in dishes) Console.WriteLine($"{d.Id}. {d.Name} | {d.Price:F2} PLN");
                                        int dishId = Int("ID dania");
                                        var dish = dishes.FirstOrDefault(d => d.Id == dishId) ?? throw new InvalidOperationException("Nie znaleziono dania");
                                        await orderService.AddItem(id, dish, Int("Liczba porcji")); break;
                                    case "4":
                                        foreach (var i in order.Items) Console.WriteLine($"{i.Dish.Id}. {i.Dish.Name} x{i.Quantity}");
                                        await orderService.RemoveItem(id, Int("ID dania")); break;
                                    case "5":
                                        Console.WriteLine($"Klient: {order.Customer.FullName} | {order.CreatedAt} | {order.Status}");
                                        foreach (var i in order.Items) Console.WriteLine($"{i.Dish.Name} x{i.Quantity} | {i.GetLineTotal():F2} PLN");
                                        Console.WriteLine($"Suma pozycji: {await orderService.CalculateTotal(id):F2} PLN | Ustalona cena: {order.Price:F2} PLN"); break;
                                    case "6": Console.WriteLine($"Do zapłaty: {await orderService.ProcessOrder(id):F2} PLN"); break;
                                    case "7": await orderService.Cancel(id); break;
                                }
                            }
                        }
                        break;
                    default:
                        Console.WriteLine("=== ZARZĄDZANIE KLIENTAMI ===");
                        choice = Menu("1. Dodaj klienta", "2. Wyświetl klientów", "3. Wyświetl zamówienia klienta", "0. Powrót");
                        if (choice == "0") break;
                        if (choice == "1") await customerService.AddCustomer(new CreateCustomerDto { FullName = Read("Imię i nazwisko"), Phone = Read("Telefon") });
                        if (choice is "2" or "3")
                        {
                            foreach (var c in await db.Customers.ToListAsync()) Console.WriteLine($"{c.Id}. {c.FullName} | {c.Phone}");
                            if (choice == "3")
                            {
                                int id = Int("ID klienta");
                                if (!await db.Customers.AnyAsync(c => c.Id == id)) throw new InvalidOperationException("Nie znaleziono klienta.");
                                foreach (var o in await db.Orders.Where(o => o.Customer.Id == id).Include(o => o.Place).Include(o => o.Items).ThenInclude(i => i.Dish).ToListAsync())
                                    Console.WriteLine($"{o.Id}. {o.Place.Name} | {o.Status} | {(o.Status == OrderStatus.Done ? o.Price : o.Items.Sum(i => i.GetLineTotal())):F2} PLN");
                            }
                        }
                        break;
                }
                if (choice == "0") break;
            }
            catch (Exception e) { Console.WriteLine($"Błąd: {ErrorMessage(e)}"); }
            Pause();
        }
    }

}
catch (Exception e)
{
    Console.WriteLine($"Błąd: {ErrorMessage(e)}");
    Pause();
}

static string Menu(params string[] options)
{
    foreach (var option in options) Console.WriteLine(option);
    return Read("Wybierz opcję");
}
static string Read(string label) { Console.Write($"{label}: "); return Console.ReadLine() ?? "0"; }
static int Int(string label)
{
    if (!int.TryParse(Read(label), out int value) || value <= 0)
        throw new FormatException($"{label}: wprowadź dodatnią liczbę całkowitą.");
    return value;
}
static decimal Positive(string label)
{
    if (!decimal.TryParse(Read(label), out decimal value))
        throw new FormatException($"{label}: wprowadź poprawną liczbę.");
    if (value <= 0)
        throw new ArgumentException($"{label}: wartość musi być większa od zera.");
    return value;
}
static void Pause() { Console.WriteLine("\nNaciśnij dowolny klawisz..."); Console.ReadKey(true); }

// Komunikaty dla użytkownika, bez szczegółów technicznych SQL.
static string ErrorMessage(Exception e)
{
    if (e.GetBaseException() is Microsoft.Data.SqlClient.SqlException sql)
        return sql.Number switch
        {
            547 => "Operacja narusza powiązania w bazie danych. Sprawdź, czy rekord nie jest używany przez inne dane.",
            2601 or 2627 => "Taki rekord już istnieje.",
            208 => "Brakuje tabeli w bazie danych. Sprawdź migracje.",
            18456 => "Nie udało się zalogować do bazy danych.",
            -2 => "Przekroczono czas oczekiwania na odpowiedź bazy danych.",
            53 or 2 or 40 or 4060 => "Nie udało się połączyć z bazą danych. Sprawdź konfigurację i serwer.",
            _ => $"Błąd bazy danych (kod SQL: {sql.Number})."
        };
    if (e is DbUpdateException) return "Nie udało się zapisać zmian w bazie danych.";
    if (e is ArgumentNullException) return "Nie znaleziono wymaganych danych lub nie podano wszystkich informacji.";
    if (e is ArgumentOutOfRangeException)
    {
        if (e.Message.Contains("Not enough stock", StringComparison.OrdinalIgnoreCase))
            return "Brak wystarczającej ilości składnika w magazynie.";
        return "Podana wartość jest poza dozwolonym zakresem. Ilość i cena muszą być dodatnie.";
    }
    if (e is FormatException) return e.Message;
    if (e is ArgumentException && e.Message.Contains("Position cannot be empty"))
        return "Stanowisko nie może być puste.";
    if (e is ArgumentException && e.Message.Contains("Order item"))
        return "Nie znaleziono dania w zamówieniu.";
    if (e is ArgumentException) return e.Message;
    if (e is InvalidOperationException)
        return e.Message switch
        {
            "Order is already Done" => "Zamówienie zostało już zrealizowane.",
            "Order is Canceled" or "Order is already Canceled" => "Zamówienie zostało już anulowane.",
            "Order is empty" => "Nie można zrealizować pustego zamówienia.",
            "Order is not in progress" => "Można modyfikować tylko zamówienia w trakcie realizacji.",
            "Dish doesn't exist" => "Nie znaleziono dania w menu restauracji.",
            "Dish is not available" => "Wybrane danie jest niedostępne.",
            "ingridient doesn't exist in storage" => "Brakuje wymaganego składnika w magazynie.",
            "not enough ingridients in storage" => "Brak wystarczającej ilości składników w magazynie.",
            "Sequence contains no elements" => "Nie znaleziono wymaganych danych.",
            _ when e.Message.StartsWith("Error with storage:") => "Nie udało się pobrać składników z magazynu. Sprawdź stan zapasów.",
            _ => e.Message
        };
    return $"Wystąpił nieoczekiwany błąd ({e.GetType().Name}).";
}

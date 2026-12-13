using Exchange.DTO.DTOs;
using Exchange.DTO.Results;
using Exchange.Model.DataModels;
using Exchange.Model.Enums;
using Exchange.Services.Interfaces;
using Exchange.Services.Interfaces.Reports;
using Exchange.Services.Reports;
using Microsoft.Extensions.Options;

namespace Exchange.ConsoleApp;

public class ConsoleUI {
    private readonly ITransactionService _transactionService;
    private readonly IStatisticsService _statisticsService;
    private readonly IReportService _reportService;
    private readonly INetworkService _networkService;
    private EmployeeDto _currentEmployee;

    public ConsoleUI(ITransactionService transactionService, IStatisticsService statisticsService, IReportService reportService, INetworkService networkService, EmployeeDto currentEmployee) {
        _transactionService = transactionService;
        _statisticsService = statisticsService;
        _reportService = reportService;
        _networkService = networkService;
        _currentEmployee = currentEmployee;
    }

    private int BranchId => _currentEmployee.BranchId
        ?? throw new InvalidOperationException("Ten pracownik nie jest przypisany do oddziału.");


    public void Run() {
        while (true) {
            ShowMainMenu();
            string choice = ReadString("Wybór");

            switch (choice) {
                case "1": HandleBuy(); break;
                case "2": HandleSell(); break;
                case "3": HandleCrossExchange(); break;
                case "4": Safe(HandleStatistics); break;
                case "5": Safe(HandleLatestTransactions); break;
                case "6": Safe(HandleReports); break;
                case "7": Safe(HandleNetworkOverview); break;
                case "8": Safe(HandleAddBranch); break;
                case "9": Safe(HandleAddEmployee); break;
                case "10": Safe(HandleSwitchEmployee); break;
                case "0": return;
                default: Console.WriteLine("Nieznana opcja."); break;
            }
        }
    }

    private void ShowMainMenu() {
        Console.WriteLine();
        Console.WriteLine("=== KANTOR ===");
        Console.WriteLine($"Zalogowany: {_currentEmployee.FullName} ({_currentEmployee.Role}), oddział: {_currentEmployee.BranchCity ?? "brak"}");
        Console.WriteLine("1. Kup walutę od klienta");
        Console.WriteLine("2. Sprzedaj walutę klientowi");
        Console.WriteLine("3. Wymień walutę na inną walutę");
        Console.WriteLine("4. Statystyki z dzisiejszego dnia");
        Console.WriteLine("5. Ostatnie transakcje");
        Console.WriteLine("6. Raporty sieci");
        Console.WriteLine("7. Oddziały i pracownicy");
        Console.WriteLine("8. Dodaj oddział");
        Console.WriteLine("9. Dodaj pracownika");
        Console.WriteLine("10. Zmień zalogowanego pracownika");
        Console.WriteLine("0. Wyjście");
    }

    private void HandleBuy() {
        string code = ReadString("Kod waluty (np. EUR)").ToUpper();
        decimal amount = ReadDecimal("Kwota");

        Safe(() => ShowReceipt(_transactionService.BuyCurrency(new CreateBuyTransactionDto {
            BranchId = BranchId, 
            EmployeeId = _currentEmployee.Id,
            CurrencyCode = code,
            Amount = amount
        })));
    }

    private void HandleSell() {
        string code = ReadString("Kod waluty (np. EUR)").ToUpper();
        decimal amount = ReadDecimal("Kwota");

        Safe(() => ShowReceipt(_transactionService.SellCurrency(new CreateSellTransactionDto { 
            BranchId = BranchId,
            EmployeeId = _currentEmployee.Id,
            CurrencyCode = code,
            Amount = amount
        })));
    }

    private void HandleCrossExchange() {
        string from = ReadString("Waluta, którą oddaje klient (np. EUR)").ToUpper();
        string to = ReadString("Waluta, którą dostaje klient (np. USD)").ToUpper();
        decimal amount = ReadDecimal($"Kwota w {from}");

        Safe(() => ShowReceipt(_transactionService.ExchangeCrossCurrency(new CreateCrossExchangeTransactionDto {
            BranchId = BranchId,
            EmployeeId = _currentEmployee.Id,
            FromCurrencyCode = from,
            ToCurrencyCode = to,
            AmountFrom = amount
        })));
    }

    private static void Safe(Action action) {
        try {
            action();
        }
        catch (Exception e) {
            Console.WriteLine($"Błąd: {e.Message}");
        }
    }

    private static void ShowReceipt(TransactionDto t) {
        Console.WriteLine();
        Console.WriteLine($"--- Paragon {t.ReceiptNumber} ---");
        Console.WriteLine($"Operacja: {t.Description}");

        //if (t.CrossTargetCurrency is null) {
        //    Console.WriteLine($"Waluta obca: {t.ForeignAmount} {t.ForeignCurrency.Code}");
        //} else {
        //    Console.WriteLine($"Oddaje: {t.ForeignAmount} {t.ForeignCurrency.Code}");
        //    Console.WriteLine($"Otrzymuje: {t.CrossTargetAmount} {t.CrossTargetCurrency.Code}");
        //}

        Console.WriteLine($"Kurs: {t.AppliedRate:0.0000}");
        Console.WriteLine($"Wartość: {t.ValueInPln} PLN");
        Console.WriteLine($"Data: {t.Date:yyyy-MM-dd HH:mm}");
    }

    private static string ReadString(string msg) {
        Console.WriteLine($"{msg}: ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    private static decimal ReadDecimal(string msg) {
        while (true) {
            string input = ReadString(msg).Replace(',', '.');

            if (decimal.TryParse(input, out decimal value))
                return value;

            Console.WriteLine("Niepoprawna liczba, spróboj ponownie.");
        }
    }

    private static int ReadInt(string msg) {
        while (true) {
            if (int.TryParse(ReadString(msg), out int value))
                return value;

            Console.WriteLine("Niepoprawna liczba, spróbuj ponownie.");
        }
    }

    private void HandleStatistics() {
        DateTime today = DateTime.Today;

        Console.WriteLine();
        Console.WriteLine($"=== Statystyki z dnia {today:yyyy-MM-dd} ===");
        Console.WriteLine($"Liczba transakcji: {_statisticsService.CountTransactions(BranchId, today)}");
        Console.WriteLine($"Łączna wartość: {_statisticsService.TotalValue(BranchId, today):0.00} PLN");
        Console.WriteLine($"Średnia wartość: {_statisticsService.AverageValue(BranchId, today):0.00} PLN");

        TransactionDto? largest = _statisticsService.LargestTransaction(BranchId, today);
        if (largest is not null)
            Console.WriteLine($"Największa transakcja: {largest.Description} ({largest.ValueInPln:0.00} PLN)");

        Console.WriteLine($"Kupna: {_statisticsService.CountOfType(BranchId, today, TransactionType.Buy)} " +
            $"({_statisticsService.TotalOfType(BranchId, today, TransactionType.Buy):0.00} PLN)");

        Console.WriteLine($"Sprzedaże: {_statisticsService.CountOfType(BranchId, today, TransactionType.Sell)} " +
            $"({_statisticsService.TotalOfType(BranchId, today, TransactionType.Sell):0.00} PLN)");

        Console.WriteLine($"Wymiany walut: {_statisticsService.CountOfType(BranchId, today, TransactionType.CrossExchange)} " +
            $"({_statisticsService.TotalOfType(BranchId, today, TransactionType.CrossExchange):0.00} PLN)");
    }

    private void HandleLatestTransactions() {
        var latest = _statisticsService.LatestTransactions(BranchId, 5);

        Console.WriteLine();
        Console.WriteLine("=== Ostatnie 5 transakcji ===");

        if (latest.Count == 0) {
            Console.WriteLine("Brak transakcji");
            return;
        }

        foreach (var t in latest)
            Console.WriteLine($"{t.ReceiptNumber} {t.Description} ({t.ValueInPln} PLN)");
    }

    private void HandleReports() {
        var reports = _reportService.GetReports();

        Console.WriteLine();
        Console.WriteLine("=== Raporty sieci ===");
        for (int i = 0; i < reports.Count; i++)
            Console.WriteLine($"{i + 1}. {reports[i].Title}");

        int number = ReadInt("Wybierz numer raportu");
        ReportDto? report = reports.FirstOrDefault(r => r.Id == number);
        if (report is null) {
            Console.WriteLine("Nie ma takiego raportu");
            return;
        }

        var rows = _reportService.Generate(report.Id);

        Console.WriteLine();
        Console.WriteLine($"+++ {report.Title} +++");

        if(rows.Count == 0) {
            Console.WriteLine("Brak transakcji");
            return;
        }

        Console.WriteLine($"{"Grupa",-20}{"Liczba",8}{"Suma PLN",15}{"Średnia PLN",15}");
        foreach(var row in rows) 
            Console.WriteLine($"{row.Label,-20}{row.Count,8}{row.TotalValuePln,15}{row.AverageValuePln,15:0.00}");

        Console.WriteLine($"{"Razem",-20}{rows.Sum(r => r.Count),8}{rows.Sum(r => r.TotalValuePln),15}");
    }

    private void HandleNetworkOverview() {
        Console.WriteLine();
        Console.WriteLine("=== Odziały i pracownicy ===");
        foreach (var branch in _networkService.GetBranches()) {
            Console.WriteLine($"Oddział {branch.Id}: {branch.City} {branch.Address}");
            foreach (var employee in _networkService.GetEmployees(branch.Id))
                Console.WriteLine($" {employee.Id}. {employee.FullName} ({employee.Role})");
        }

        Console.WriteLine("Administratorzy sieci:");
        foreach (var admin in _networkService.GetAdministrators())
            Console.WriteLine($" {admin.Id}. {admin.FullName}");
    }

    private void HandleAddBranch() {
        string address = ReadString("Adres");
        string city = ReadString("Miasto");

        BranchDto branch = _networkService.AddBranch(_currentEmployee.Id, new CreateBranchDto { 
            Address = address,
            City = city
        });
        Console.WriteLine($"Dodano oddział {branch.Id}: {branch.City}, {branch.Address}");
    }

    private void HandleAddEmployee() {
        int branchId = ReadInt("Id oddziału");
        int roleNumber = ReadInt("Rola (1 - kasjer, 2 - kierownik)");
        string firstName = ReadString("Imię");
        string lastName = ReadString("Nazwisko");
        string email = ReadString("E-mail");

        EmployeeRole role = roleNumber == 2 ? EmployeeRole.BranchManager : EmployeeRole.Cashier;

        EmployeeDto employee = _networkService.AddEmployee(_currentEmployee.Id, new CreateEmployeeDto {
            BranchId = branchId, 
            Role = role, 
            FirstName = firstName,
            LastName = lastName,
            Email = email
        });
        Console.WriteLine($"Dodano pracownika {employee.Id}: {employee.FullName} ({employee.Role})");
    }

    private void HandleSwitchEmployee() {
        int id = ReadInt("Id pracownika");

        _currentEmployee = _networkService.GetEmployee(id);
        Console.WriteLine($"Zalogowano jako {_currentEmployee.FullName}");
    }
}

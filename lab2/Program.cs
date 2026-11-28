
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Net.WebRequestMethods;

namespace MpkSystem;

// Zadanie 1 - Typy wyliczeniowe i klasa Stop

public enum StopType
{
    Standard,
    OnDemand
}

public enum RouteType
{
    Tram,
    Bus
}

public enum DrivingLicense
{
    Tram,
    Bus
}

public class Stop
{
    public string Name { get; set; }
    public string Address { get; set; }
    public StopType Type { get; set; }

    public Stop(string name, string address,
        StopType type = StopType.Standard)
    {
        Name = name;
        Address = address;
        Type = type;
    }
}


// Zadanie 2 - Klasa Route

public class Route
{
    public int Number { get; set; }
    public string Name { get; set; }
    public double LengthKm { get; set; }
    public RouteType RouteType { get; set; }

    public List<Stop> Stops { get; } = [];

    public Route(int number, string name,
        double lengthKm, RouteType routeType)
    {
        if (!double.IsFinite(lengthKm) || lengthKm <= 0)
        {
            throw new ArgumentException(
                "Długość trasy musi być dodatnia.");
        }

        Number = number;
        Name = name;
        LengthKm = lengthKm;
        RouteType = routeType;
    }

    public void AddStop(Stop stop)
    {
        ArgumentNullException.ThrowIfNull(stop);
        Stops.Add(stop);
    }
}


// Zadanie 3 - Klasy Vehicle, Bus i Tram

public class Vehicle
{
    public int FleetNumber { get; set; }
    public double Mileage { get; private set; }
    public double MileageAtLastInspection { get; private set; }

    protected double InspectionIntervalKm { get; }

    public Vehicle(int fleetNumber, double inspectionIntervalKm)
    {
        if (!double.IsFinite(inspectionIntervalKm) ||
            inspectionIntervalKm <= 0)
        {
            throw new ArgumentException(
                "Limit kilometrów musi być dodatni.");
        }

        FleetNumber = fleetNumber;
        InspectionIntervalKm = inspectionIntervalKm;
    }

    // Aktualizacja przebiegu pojazdu
    public void AddMileage(double kilometers)
    {
        if (!double.IsFinite(kilometers) || kilometers <= 0)
        {
            throw new ArgumentException(
                "Liczba kilometrów musi być dodatnia.");
        }

        Mileage += kilometers;
    }

    // Sprawdzenie, czy pojazd wymaga przegladu
    public bool RequiresInspection()
    {
        return Mileage - MileageAtLastInspection
            >= InspectionIntervalKm;
    }

    // Wykonanie przegladu
    public void PerformInspection()
    {
        MileageAtLastInspection = Mileage;
    }

    // Obliczanie kosztu eksploatacji
    public virtual decimal CalculateOperatingCost(double kilometers)
    {
        if (!double.IsFinite(kilometers) || kilometers < 0)
        {
            throw new ArgumentException(
                "Liczba kilometrów nie może być ujemna.");
        }

        return 0m;
    }
}


// Klasa Bus

public class Bus : Vehicle
{
    public decimal FuelConsumptionPer100Km { get; }
    public decimal FuelPricePerLiter { get; }

    public Bus(int fleetNumber,
        decimal fuelConsumptionPer100Km,
        decimal fuelPricePerLiter)
        : base(fleetNumber, 15000)
    {
        if (fuelConsumptionPer100Km <= 0)
        {
            throw new ArgumentException(
                "Spalanie musi być dodatnie.");
        }

        if (fuelPricePerLiter < 0)
        {
            throw new ArgumentException(
                "Cena paliwa nie może być ujemna.");
        }

        FuelConsumptionPer100Km = fuelConsumptionPer100Km;
        FuelPricePerLiter = fuelPricePerLiter;
    }

    public override decimal CalculateOperatingCost(double kilometers)
    {
        if (!double.IsFinite(kilometers) || kilometers < 0)
        {
            throw new ArgumentException(
                "Liczba kilometrów nie może być ujemna.");
        }

        decimal fuelConsumed = (decimal)kilometers
            * FuelConsumptionPer100Km / 100m;

        return fuelConsumed * FuelPricePerLiter;
    }
}


// Klasa Tram

public class Tram : Vehicle
{
    public decimal EnergyConsumptionKWhPerKm { get; }
    public decimal ElectricityPricePerKWh { get; }

    public Tram(int fleetNumber,
        decimal energyConsumptionKWhPerKm,
        decimal electricityPricePerKWh)
        : base(fleetNumber, 20000)
    {
        if (energyConsumptionKWhPerKm <= 0)
        {
            throw new ArgumentException(
                "Zużycie energii musi być dodatnie.");
        }

        if (electricityPricePerKWh < 0)
        {
            throw new ArgumentException(
                "Cena energii nie może być ujemna.");
        }

        EnergyConsumptionKWhPerKm = energyConsumptionKWhPerKm;
        ElectricityPricePerKWh = electricityPricePerKWh;
    }

    public override decimal CalculateOperatingCost(double kilometers)
    {
        if (!double.IsFinite(kilometers) || kilometers < 0)
        {
            throw new ArgumentException(
                "Liczba kilometrów nie może być ujemna.");
        }

        return (decimal)kilometers
            * EnergyConsumptionKWhPerKm
            * ElectricityPricePerKWh;
    }
}


// Zadanie 4 - Klasy Employee, Driver i OfficeEmployee

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public Employee(int id, string firstName, string lastName)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
    }

    public virtual decimal CalculateSalary()
    {
        return 0m;
    }
}


// Klasa Driver

public class Driver : Employee
{
    public decimal HourlyRate { get; set; }
    public int HoursWorked { get; set; }
    public DrivingLicense DrivingLicense { get; set; }

    public Driver(int id, string firstName, string lastName,
        decimal hourlyRate, int hoursWorked,
        DrivingLicense drivingLicense)
        : base(id, firstName, lastName)
    {
        if (hourlyRate < 0)
        {
            throw new ArgumentException(
                "Stawka godzinowa nie może być ujemna.");
        }

        if (hoursWorked < 0)
        {
            throw new ArgumentException(
                "Liczba godzin nie może być ujemna.");
        }

        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
        DrivingLicense = drivingLicense;
    }

    public override decimal CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }
}


// Klasa OfficeEmployee

public class OfficeEmployee : Employee
{
    public decimal MonthlySalary { get; set; }

    public OfficeEmployee(int id, string firstName,
        string lastName, decimal salary)
        : base(id, firstName, lastName)
    {
        if (salary < 0)
        {
            throw new ArgumentException(
                "Pensja nie może być ujemna.");
        }

        MonthlySalary = salary;
    }

    public override decimal CalculateSalary()
    {
        return MonthlySalary;
    }
}


// Zadanie 5 - Klasy Trip i Payment

public class Trip
{
    public Driver Driver { get; }
    public Vehicle Vehicle { get; }
    public Route Route { get; }
    public DateTime Date { get; }

    public Trip(Driver driver, Vehicle vehicle,
        Route route, DateTime date)
    {
        ArgumentNullException.ThrowIfNull(driver);
        ArgumentNullException.ThrowIfNull(vehicle);
        ArgumentNullException.ThrowIfNull(route);

        Driver = driver;
        Vehicle = vehicle;
        Route = route;
        Date = date;
    }

    public decimal CalculateCost()
    {
        return Vehicle.CalculateOperatingCost(Route.LengthKm);
    }

    public void RegisterTrip()
    {
        Vehicle.AddMileage(Route.LengthKm);
    }
}


// Klasa Payment

public class Payment
{
    public Employee Employee { get; }
    public DateTime Date { get; }
    public decimal Amount { get; }

    public Payment(Employee employee, DateTime date, decimal amount)
    {
        Employee = employee;
        Date = date;
        Amount = amount;
    }
}


// Zadanie 6 - Klasa PublicTransportCompany

public class PublicTransportCompany
{
    public List<Vehicle> Vehicles { get; } = new List<Vehicle>();

    public List<Driver> Drivers { get; } = new List<Driver>();

    public List<Employee> OfficeEmployees { get; } =
        new List<Employee>();

    public List<Route> Routes { get; } = new List<Route>();

    public List<Trip> Trips { get; } = new List<Trip>();

    public List<Payment> Payments { get; } = new List<Payment>();


    // Dodawanie pojazdu
    public void AddVehicle(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);

        if (Vehicles.Any(v => v.FleetNumber == vehicle.FleetNumber))
        {
            throw new InvalidOperationException(
                "Numer taborowy już istnieje.");
        }

        Vehicles.Add(vehicle);
    }

    // Dodawanie kierowcy
    public void AddDriver(Driver driver)
    {
        ArgumentNullException.ThrowIfNull(driver);

        if (Drivers.Any(d => d.Id == driver.Id))
        {
            throw new InvalidOperationException(
                $"Kierowca o ID {driver.Id} już istnieje.");
        }

        Drivers.Add(driver);
    }

    // Dodawanie pracownika biurowego
    public void AddOfficeEmployee(Employee officeEmployee)
    {
        ArgumentNullException.ThrowIfNull(officeEmployee);

        if (OfficeEmployees.Any(e => e.Id == officeEmployee.Id))
        {
            throw new InvalidOperationException(
                $"Pracownik o ID {officeEmployee.Id} już istnieje.");
        }

        OfficeEmployees.Add(officeEmployee);
    }

    // Dodawanie trasy
    public void AddRoute(Route route)
    {
        ArgumentNullException.ThrowIfNull(route);

        if (Routes.Any(r => r.Number == route.Number))
        {
            throw new InvalidOperationException(
                "Numer trasy już istnieje.");
        }

        Routes.Add(route);
    }

    // Dodawanie kursu
    public void AddTrip(Trip trip)
    {
        ArgumentNullException.ThrowIfNull(trip);

        if (!Vehicles.Contains(trip.Vehicle))
        {
            throw new InvalidOperationException(
                "Pojazd nie należy do MPK.");
        }

        if (!Drivers.Contains(trip.Driver))
        {
            throw new InvalidOperationException(
                "Kierowca nie należy do MPK.");
        }

        if (!Routes.Contains(trip.Route))
        {
            throw new InvalidOperationException(
                "Trasa nie należy do MPK.");
        }

        Trips.Add(trip);
    }

    // Lista pojazdow wymagajacych przegladu
    public List<Vehicle> GetVehiclesRequiringInspection()
    {
        return Vehicles.Where(v => v.RequiresInspection()).ToList();
    }

    // Obliczanie wynagrodzenia pracownika
    public static decimal CalculatePayment(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        return employee.CalculateSalary();
    }

    // Wyplata wynagrodzenia
    public Payment PaySalary(Employee employee, DateTime date)
    {
        ArgumentNullException.ThrowIfNull(employee);

        decimal amount = CalculatePayment(employee);

        Payment payment = new Payment(employee, date, amount);

        Payments.Add(payment);

        return payment;
    }
}


// Program glowny - testowanie systemu MPK

public class Program
{
    public static void Main()
    {
        PublicTransportCompany company =
            new PublicTransportCompany();

        // Tworzenie kierowcow

        Driver busDriver = new Driver(
            1, "Jan", "Kowalski", 35m, 160, DrivingLicense.Bus);

        Driver tramDriver = new Driver(
            2, "Anna", "Nowak", 40m, 160, DrivingLicense.Tram);

        company.AddDriver(busDriver);
        company.AddDriver(tramDriver);

        // Tworzenie pracownika biurowego

        Employee officeEmployee = new OfficeEmployee(
            3, "Piotr", "Wiśniewski", 6000m);

        company.AddOfficeEmployee(officeEmployee);

        // Tworzenie pojazdow

        Vehicle bus = new Bus(101, 30m, 6.50m);

        Vehicle tram = new Tram(201, 3m, 1.20m);

        company.AddVehicle(bus);
        company.AddVehicle(tram);

        // Tworzenie tras i przystankow

        Route busRoute = new Route(
            10, "Centrum - Dworzec", 20, RouteType.Bus);

        busRoute.AddStop(new Stop(
            "Centrum", "Plac Centralny", StopType.Standard));

        busRoute.AddStop(new Stop(
            "Park", "Ulica Parkowa", StopType.OnDemand));

        Route tramRoute = new Route(
            20, "Centrum - Zajezdnia", 15, RouteType.Tram);

        tramRoute.AddStop(new Stop(
            "Dworzec", "Ulica Kolejowa", StopType.Standard));

        company.AddRoute(busRoute);
        company.AddRoute(tramRoute);

        // Tworzenie kursow

        Trip busTrip = new Trip(
            busDriver, bus, busRoute, DateTime.Today);

        Trip tramTrip = new Trip(
            tramDriver, tram, tramRoute, DateTime.Today);

        company.AddTrip(busTrip);
        company.AddTrip(tramTrip);

        // Koszty eksploatacji

        Console.WriteLine("\n--- Koszty eksploatacji ---");

        Console.WriteLine(
            $"Koszt kursu autobusu: {busTrip.CalculateCost():C}");

        Console.WriteLine(
            $"Koszt kursu tramwaju: {tramTrip.CalculateCost():C}");

        // Wynagrodzenia

        Console.WriteLine("\n--- Wynagrodzenia ---");

        List<Employee> employees = new List<Employee>();

        employees.Add(busDriver);
        employees.Add(tramDriver);
        employees.Add(officeEmployee);

        foreach (Employee employee in employees)
        {
            Console.WriteLine(
                $"{employee.FirstName} {employee.LastName}: " +
                $"{PublicTransportCompany.CalculatePayment(employee):C}");
        }

        // Trasy i przystanki

        Console.WriteLine("\n--- Trasy i przystanki ---");

        Console.WriteLine(
            $"Trasa: {busRoute.Name}, rodzaj: {busRoute.RouteType}");

        foreach (Stop stop in busRoute.Stops)
        {
            Console.WriteLine($"{stop.Name} - {stop.Type}");
        }

        Console.WriteLine(
            $"Uprawnienia Jana: {busDriver.DrivingLicense}");

        // Rejestrowanie wykonanych kursow

        Console.WriteLine("\n--- Zakończenia kursów ---");

        busTrip.RegisterTrip();
        tramTrip.RegisterTrip();

        Console.WriteLine(
            $"Przebieg autobusu: {bus.Mileage} km");

        Console.WriteLine(
            $"Przebieg tramwaju: {tram.Mileage} km");

        // Sprawdzanie przegladow

        Console.WriteLine("\n--- Przeglądy ---");

        bus.AddMileage(15000);

        foreach (Vehicle vehicle in
            company.GetVehiclesRequiringInspection())
        {
            Console.WriteLine(
                $"Pojazd {vehicle.FleetNumber} wymaga przeglądu. " +
                $"Przebieg: {vehicle.Mileage} km");
        }

        bus.PerformInspection();

        Console.WriteLine(
            "Czy autobus wymaga przeglądu po wykonaniu przeglądu? " +
            (bus.RequiresInspection() ? "Tak" : "Nie"));

        // Wyplaty

        Console.WriteLine("\n--- Wypłaty ---");

        Payment payment = company.PaySalary(
            busDriver, DateTime.Today);

        Console.WriteLine(
            $"Wypłacono {payment.Employee.FirstName} " +
            $"{payment.Employee.LastName}: {payment.Amount:C}");

        Console.ReadKey();
    }
}

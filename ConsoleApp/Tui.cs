using System.Globalization;
using Model.Enums;
using Services;
using Services.DTO;

namespace ConsoleApp;

// Reads a command line, runs it and prints the result. Commands are case independent:
// the line is split into words and turned into upper case before it is looked at.
public class Tui(
    IParkingLotService lots,
    IParkingSlotService slots,
    ICustomerService customers,
    IReservationService reservations,
    IPaymentService payments)
{
    private IParkingLotService Lots { get; } = lots;
    private IParkingSlotService Slots { get; } = slots;
    private ICustomerService Customers { get; } = customers;
    private IReservationService Reservations { get; } = reservations;
    private IPaymentService Payments { get; } = payments;

    public async Task Run()
    {
        Ui.Banner();
        while (true)
        {
            Ui.Write("> ", ConsoleColor.Green);
            var line = Console.ReadLine();
            if (line is null)
                return; // the input was closed (Ctrl+Z / Ctrl+D)

            var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(w => w.ToUpperInvariant()).ToArray();
            if (words.Length == 0)
                continue;

            try
            {
                switch (words[0])
                {
                    case "SHOW": await Show(words); break;
                    case "GET": await Get(words); break;
                    case "ADD": await Add(words); break;
                    case "UPDATE": await Update(words); break;
                    case "DELETE": await Delete(words); break;
                    case "CLEAR": Ui.Clear(); continue;
                    case "HELP": Ui.Help(); break;
                    case "EXIT": return;
                    default: Ui.Fail("INVALID COMMAND", "type HELP"); break;
                }
            }
            catch (EndOfStreamException) { return; } // the input was closed in the middle of ADD / UPDATE
            catch (KeyNotFoundException e) { Ui.Fail("NOT FOUND", e.Message); }
            catch (ArgumentException e) { Ui.Fail("INVALID", e.Message); }
            catch (AlreadyExistsException e) { Ui.Fail("ALREADY EXISTS", e.Message); }
            catch (InvalidOperationException e) { Ui.Fail(words[0] == "DELETE" ? "IN USE" : "OVERLAP FOUND", e.Message); }
            catch (Exception e) { Ui.Fail("ERROR", (e.InnerException ?? e).Message); }

            Console.WriteLine();
        }
    }

    // ---------- SHOW {customers|reservations|lots|slots|payments} [GROUP field] ----------

    private async Task Show(string[] words)
    {
        if (!TryGetGroup(words, 2, out var group))
        {
            Ui.Fail("INVALID COMMAND", "type HELP");
            return;
        }

        switch (words.ElementAtOrDefault(1))
        {
            case "CUSTOMERS": Print(await Customers.GetAll(), group); break;
            case "RESERVATIONS": Print(await Reservations.GetAll(), group); break;
            case "LOTS": Print(await Lots.GetAll(), group); break;
            case "SLOTS": Print(await Slots.GetAll(), group); break;
            case "PAYMENTS": Print(await Payments.GetAll(), group); break;
            default: Ui.Fail("INVALID COMMAND", "type HELP"); break;
        }
    }

    // ---------- GET {customer|lot|slot|reservation|payment} BY ID [id]   GET {reservation|payment} BY USER [id]   GET slot BY LOT [id] ----------
    // (each one with an optional GROUP field at the end)

    private async Task Get(string[] words)
    {
        if (words.Length < 5 || words[2] != "BY" || !int.TryParse(words[4], out var id) || !TryGetGroup(words, 5, out var group))
        {
            Ui.Fail("INVALID COMMAND", "type HELP");
            return;
        }

        switch ((words[1], words[3]))
        {
            case ("CUSTOMER", "ID"): Print(await OneOrNone(() => Customers.GetById(id)), group); break;
            case ("LOT", "ID"): Print(await OneOrNone(() => Lots.GetById(id)), group); break;
            case ("SLOT", "ID"): Print(await OneOrNone(() => Slots.GetById(id)), group); break;
            case ("RESERVATION", "ID"): Print(await OneOrNone(() => Reservations.GetById(id)), group); break;
            case ("PAYMENT", "ID"): Print(await OneOrNone(() => Payments.GetById(id)), group); break;
            case ("RESERVATION", "USER"): Print(await Reservations.GetByCustomer(id), group); break;
            case ("PAYMENT", "USER"): Print(await Payments.GetByCustomer(id), group); break;
            case ("SLOT", "LOT"): Print(await Slots.GetByLot(id), group); break;
            default: Ui.Fail("INVALID COMMAND", "type HELP"); break;
        }
    }

    // GetById throws when the id does not exist. For GET that just means "nothing found".
    private static async Task<List<T>> OneOrNone<T>(Func<Task<T>> getById)
    {
        try
        {
            return [await getById()];
        }
        catch (KeyNotFoundException)
        {
            return [];
        }
    }

    // The optional ending "GROUP field". index = the position where it would start. False = something else is there.
    private static bool TryGetGroup(string[] words, int index, out string? field)
    {
        field = null;
        if (words.Length == index)
            return true;

        if (words.Length == index + 2 && words[index] == "GROUP")
        {
            field = words[index + 1];
            return true;
        }

        return false;
    }

    // ---------- ADD {customer|reservation|lot|slot|payment} ----------

    private async Task Add(string[] words)
    {
        switch (words.ElementAtOrDefault(1))
        {
            case "CUSTOMER": Print(await Saved(Customers.Create(AskCustomer(null)), "ADDED")); break;
            case "RESERVATION": Print(await Saved(Reservations.Create(AskReservation(null)), "ADDED")); break;
            case "LOT": Print(await Saved(Lots.Create(AskLot(null)), "ADDED")); break;
            case "SLOT": Print(await Saved(Slots.Create(AskSlot(null)), "ADDED")); break;
            case "PAYMENT": Print(await Saved(Payments.Create(AskPayment()), "ADDED")); break;
            default: Ui.Fail("INVALID COMMAND", "type HELP"); break;
        }
    }

    // ---------- UPDATE {customer|reservation|lot|slot} [id] ----------
    // GetById runs first (NOT FOUND if the id does not exist) and gives the old values for the questions.

    private async Task Update(string[] words)
    {
        var what = words.ElementAtOrDefault(1);
        if (what is not ("CUSTOMER" or "RESERVATION" or "LOT" or "SLOT"))
        {
            Ui.Fail("INVALID COMMAND", "type HELP");
            return;
        }

        var id = GetId(words);
        switch (what)
        {
            case "CUSTOMER": Print(await Saved(Customers.Update(id, AskCustomer(await Customers.GetById(id))), "UPDATED")); break;
            case "RESERVATION": Print(await Saved(Reservations.Update(id, AskReservation(await Reservations.GetById(id))), "UPDATED")); break;
            case "LOT": Print(await Saved(Lots.Update(id, AskLot(await Lots.GetById(id))), "UPDATED")); break;
            case "SLOT": Print(await Saved(Slots.Update(id, AskSlot(await Slots.GetById(id))), "UPDATED")); break;
        }
    }

    // ---------- DELETE {customer|reservation|lot|slot} [id] ----------
    // Payments are only added, never deleted. A lot with slots, a slot with reservations and a customer
    // with reservations or payments cannot be deleted (IN USE).

    private async Task Delete(string[] words)
    {
        var what = words.ElementAtOrDefault(1);
        if (what is not ("CUSTOMER" or "RESERVATION" or "LOT" or "SLOT"))
        {
            Ui.Fail("INVALID COMMAND", "type HELP");
            return;
        }

        var id = GetId(words);
        switch (what)
        {
            case "CUSTOMER": await Customers.Delete(id); break;
            case "RESERVATION": await Reservations.Delete(id); break;
            case "LOT": await Lots.Delete(id); break;
            case "SLOT": await Slots.Delete(id); break;
        }

        Ui.Ok("DELETED");
    }

    // The id written after the kind ("UPDATE lot 3"), or asked for when there is none.
    private static int GetId(string[] words) =>
        words.Length > 2 && int.TryParse(words[2], out var given) ? given : Ui.Ask<int>("Id");

    // Waits for the add / update, prints ADDED / UPDATED and returns the saved item so it can be printed.
    private static async Task<T[]> Saved<T>(Task<T> save, string status)
    {
        var item = await save;
        Ui.Ok(status);
        return [item];
    }

    // ---------- one question per value of the CreateDto (old is null when adding) ----------

    private static CreateCustomerDto AskCustomer(CustomerDto? old) => new()
    {
        FirstName = Ui.Ask<string>("FirstName", old?.FirstName),
        LastName = Ui.Ask<string>("LastName", old?.LastName),
        Email = Ui.Ask<string>("Email", old?.Email),
    };

    private static CreateParkingLotDto AskLot(ParkingLotDto? old) => new()
    {
        Name = Ui.Ask<string>("Name", old?.Name),
        Address = Ui.Ask<string>("Address", old?.Address),
    };

    private static CreateParkingSlotDto AskSlot(ParkingSlotDto? old) => new()
    {
        ParkingLotId = Ui.Ask<int>("ParkingLotId", old?.ParkingLotId),
        Number = Ui.Ask<string>("Number", old?.Number),
        Flags = Ui.Ask<SlotFlags>("Flags (Standard, WithCharging)", old?.Flags),
    };

    private static CreateReservationDto AskReservation(ReservationDto? old) => new()
    {
        ParkingSlotId = Ui.Ask<int>("ParkingSlotId", old?.ParkingSlotId),
        CustomerId = Ui.Ask<int>("CustomerId", old?.CustomerId),
        Start = Ui.Ask<DateTime>("Start (yyyy-MM-dd HH:mm)", old?.Start),
        End = Ui.Ask<DateTime>("End (yyyy-MM-dd HH:mm)", old?.End),
    };

    private static CreatePaymentDto AskPayment() => new()
    {
        CustomerId = Ui.Ask<int>("CustomerId"),
        Amount = Ui.Ask<decimal>($"Amount ({AppInfo.MoneyUnit})"),
    };

    // ---------- printing: the headers, the row and the GROUP fields of each kind of item ----------

    private static void Print(IEnumerable<CustomerDto> items, string? group = null) =>
        Ui.Print(items, ["Id", "FirstName", "LastName", "Email"],
            c => [c.Id.ToString(), c.FirstName, c.LastName, c.Email], group,
            ("ID", c => c.Id), ("FIRSTNAME", c => c.FirstName), ("LASTNAME", c => c.LastName),
            ("EMAIL", c => c.Email), ("NAME", c => $"{c.FirstName} {c.LastName}"));

    private static void Print(IEnumerable<ParkingLotDto> items, string? group = null) =>
        Ui.Print(items, ["Id", "Name", "Address"],
            l => [l.Id.ToString(), l.Name, l.Address], group,
            ("ID", l => l.Id), ("NAME", l => l.Name), ("ADDRESS", l => l.Address));

    private static void Print(IEnumerable<ParkingSlotDto> items, string? group = null) =>
        Ui.Print(items, ["Id", "Lot", "Number", "Flags"],
            s => [s.Id.ToString(), s.ParkingLotId.ToString(), s.Number, s.Flags.ToString()], group,
            ("ID", s => s.Id), ("LOT", s => s.ParkingLotId), ("NUMBER", s => s.Number), ("FLAGS", s => s.Flags));

    private static void Print(IEnumerable<ReservationDto> items, string? group = null) =>
        Ui.Print(items, ["Id", "Slot", "Customer", "Start", "End"],
            r => [r.Id.ToString(), r.ParkingSlotId.ToString(), r.CustomerId.ToString(), Time(r.Start), Time(r.End)], group,
            ("ID", r => r.Id), ("SLOT", r => r.ParkingSlotId), ("USER", r => r.CustomerId),
            ("START", r => Time(r.Start)), ("END", r => Time(r.End)), ("DAY", r => Time(r.Start)[..10]));

    private static void Print(IEnumerable<PaymentDto> items, string? group = null) =>
        Ui.Print(items, ["Id", "Customer", "Amount", "Paid at"],
            p => [p.Id.ToString(), p.CustomerId.ToString(), Money(p.Amount), Time(p.PaidAt)], group,
            ("ID", p => p.Id), ("USER", p => p.CustomerId), ("AMOUNT", p => p.Amount),
            ("PAIDAT", p => Time(p.PaidAt)), ("DAY", p => Time(p.PaidAt)[..10]));

    private static string Time(DateTime time) => time.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    private static string Money(decimal amount) => $"{amount.ToString("0.00", CultureInfo.InvariantCulture)} {AppInfo.MoneyUnit}";
}

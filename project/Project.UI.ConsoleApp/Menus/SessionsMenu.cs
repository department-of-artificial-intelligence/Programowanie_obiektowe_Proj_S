using Project.DTO.ChargingSession;
using Project.Logic.Services;
using Project.UI.ConsoleApp.Common;

namespace Project.UI.ConsoleApp.Menus;

internal sealed class SessionsMenu : Menu
{
    // Statuses arrive from the DTOs as text.
    private const string ActiveStatus = "Active";
    private const string CompletedStatus = "Completed";
    private const string AvailableStatus = "Available";

    private readonly ChargingSessionApplicationService _sessions;
    private readonly UserApplicationService _users;
    private readonly CarApplicationService _cars;
    private readonly ChargingStationApplicationService _stations;
    private readonly EntityPicker _picker;

    public SessionsMenu(
        ChargingSessionApplicationService sessions,
        UserApplicationService users,
        CarApplicationService cars,
        ChargingStationApplicationService stations,
        EntityPicker picker)
    {
        _sessions = sessions;
        _users = users;
        _cars = cars;
        _stations = stations;
        _picker = picker;

        Items =
        [
            new("Start session", StartAsync),
            new("Finish session", FinishAsync),
            new("Cancel session", CancelAsync),
            new("List all sessions", ListAllAsync),
            new("List sessions of a user", ListByUserAsync)
        ];
    }

    protected override string Title => "Charging sessions";

    protected override IReadOnlyList<MenuItem> Items { get; }

    private async Task StartAsync()
    {
        var user = await _picker.PickUserAsync();
        if (user == null)
            return;

        if (!user.IsActive)
        {
            ConsoleOutput.Error("This user is inactive. Activate the user to start a session.");
            return;
        }

        var activeCars = (await _cars.GetByOwnerIdAsync(user.UserId))
            .Where(car => car.IsActive)
            .ToList();

        var car = _picker.PickCar(activeCars);
        if (car == null)
            return;

        var availableStations = (await _stations.GetAllAsync())
            .Where(station => station.Status == AvailableStatus)
            .ToList();

        var station = _picker.PickStation(availableStations, "Select an available station:");
        if (station == null)
            return;

        var session = await _sessions.StartSessionAsync(new StartChargingSessionDto
        {
            UserId = user.UserId,
            CarId = car.CarId,
            StationId = station.StationId
        });

        ConsoleOutput.Success($"Charging session started (status: {session.Status}).");
    }

    private async Task FinishAsync()
    {
        var session = await PickActiveSessionAsync();
        if (session == null)
            return;

        decimal energy = ConsoleInput.ReadPositiveDecimal("Energy consumed (kWh)");
        decimal price = ConsoleInput.ReadPositiveDecimal("Price per kWh");

        bool finished = await _sessions.FinishSessionAsync(new FinishChargingSessionDto
        {
            UserId = session.UserId,
            SessionId = session.SessionId,
            StationId = session.StationId,
            EnergyConsumedKWh = energy,
            PricePerKWh = price
        });

        if (finished)
            ConsoleOutput.Success($"Session finished. Total cost: {energy * price:F2}");
        else
            ConsoleOutput.Error("Payment failed: insufficient wallet balance. The session is still active.");
    }

    private async Task CancelAsync()
    {
        var session = await PickActiveSessionAsync();
        if (session == null || !ConsoleInput.Confirm("Cancel this session?"))
            return;

        await _sessions.CancelSessionAsync(new CancelChargingSessionDto
        {
            SessionId = session.SessionId,
            StationId = session.StationId
        });

        ConsoleOutput.Success("Session cancelled.");
    }

    private async Task ListAllAsync() =>
        await PrintSessionsAsync(await _sessions.GetAllAsync());

    private async Task ListByUserAsync()
    {
        var user = await _picker.PickUserAsync();
        if (user == null)
            return;

        await PrintSessionsAsync(await _sessions.GetByUserIdAsync(user.UserId));
    }

    private async Task<ChargingSessionDto?> PickActiveSessionAsync()
    {
        var activeSessions = (await _sessions.GetAllAsync())
            .Where(session => session.Status == ActiveStatus)
            .OrderByDescending(session => session.StartedAt)
            .ToList();

        return ConsoleInput.Pick(
            "Select an active session:",
            activeSessions,
            await CreateSessionLabelAsync(),
            "There are no active sessions.");
    }

    private async Task PrintSessionsAsync(IReadOnlyList<ChargingSessionDto> sessions)
    {
        var label = await CreateSessionLabelAsync();

        ConsoleOutput.PrintList(
            sessions.OrderByDescending(session => session.StartedAt).ToList(),
            "No sessions found.",
            label);
    }

    // Builds a function that turns a session into one readable line:
    // "date | user | car | station | status [| energy, cost]".
    private async Task<Func<ChargingSessionDto, string>> CreateSessionLabelAsync()
    {
        var users = (await _users.GetAllAsync()).ToDictionary(user => user.UserId);
        var cars = (await _cars.GetAllAsync()).ToDictionary(car => car.CarId);
        var stations = (await _stations.GetAllAsync()).ToDictionary(station => station.StationId);

        return session =>
        {
            string user = users.TryGetValue(session.UserId, out var foundUser)
                ? foundUser.Name
                : "unknown user";

            string car = cars.TryGetValue(session.CarId, out var foundCar)
                ? $"{foundCar.Brand} {foundCar.Model}"
                : "unknown car";

            string station = stations.TryGetValue(session.StationId, out var foundStation)
                ? foundStation.Name
                : "unknown station";

            string label =
                $"{session.StartedAt.ToLocalTime():yyyy-MM-dd HH:mm} | {user} | {car} | {station} | {session.Status}";

            if (session.Status == CompletedStatus)
                label += $" | {session.EnergyConsumedKWh:0.##} kWh, cost {session.TotalCost:F2}";

            return label;
        };
    }
}

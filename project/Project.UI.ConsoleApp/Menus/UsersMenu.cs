using Project.DTO.User;
using Project.Logic.Services;
using Project.UI.ConsoleApp.Common;

namespace Project.UI.ConsoleApp.Menus;

internal sealed class UsersMenu : Menu
{
    private readonly UserApplicationService _users;
    private readonly EntityPicker _picker;

    public UsersMenu(UserApplicationService users, EntityPicker picker)
    {
        _users = users;
        _picker = picker;

        Items =
        [
            new("List users", ListAsync),
            new("Create user", CreateAsync),
            new("Edit user", EditAsync),
            new("Delete user", DeleteAsync),
            new("Deactivate user", DeactivateAsync),
            new("Activate user", ActivateAsync)
        ];
    }

    protected override string Title => "Users";

    protected override IReadOnlyList<MenuItem> Items { get; }

    private async Task ListAsync() =>
        ConsoleOutput.PrintList(await _users.GetAllAsync(), "No users yet.", DisplayLabels.User);

    private async Task CreateAsync()
    {
        Console.WriteLine();

        var created = await _users.CreateAsync(new CreateUserDto
        {
            Name = ConsoleInput.ReadText("Name"),
            Email = ConsoleInput.ReadText("Email"),
            Password = ConsoleInput.ReadPassword("Password (min. 8 characters)")
        });

        ConsoleOutput.Success($"User created: {DisplayLabels.User(created)}");
    }

    private async Task EditAsync()
    {
        var user = await _picker.PickUserAsync();
        if (user == null)
            return;

        Console.WriteLine("Press Enter to keep the current value.");

        bool updated = await _users.UpdateAsync(new UpdateUserDto
        {
            UserId = user.UserId,
            Name = ConsoleInput.ReadText("Name", user.Name),
            Email = ConsoleInput.ReadText("Email", user.Email)
        });

        if (updated)
            ConsoleOutput.Success("User updated.");
        else
            ConsoleOutput.Error("User not found.");
    }

    private async Task DeleteAsync()
    {
        var user = await _picker.PickUserAsync();
        if (user == null || !ConsoleInput.Confirm($"Delete user '{user.Name}'?"))
            return;

        if (await _users.DeleteAsync(user.UserId))
            ConsoleOutput.Success("User deleted.");
        else
            ConsoleOutput.Error("User not found.");
    }

    private async Task DeactivateAsync()
    {
        var user = await _picker.PickUserAsync();
        if (user == null || !ConsoleInput.Confirm($"Deactivate user '{user.Name}'?"))
            return;

        if (await _users.DeactivateAsync(user.UserId))
            ConsoleOutput.Success("User deactivated.");
        else
            ConsoleOutput.Error("User not found.");
    }

    private async Task ActivateAsync()
    {
        var user = await _picker.PickUserAsync();
        if (user == null)
            return;

        if (await _users.ActivateAsync(user.UserId))
            ConsoleOutput.Success("User activated.");
        else
            ConsoleOutput.Error("User not found.");
    }
}

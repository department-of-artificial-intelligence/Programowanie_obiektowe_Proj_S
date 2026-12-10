using ProxmoxManager.ConsoleUI.Helpers;
using ProxmoxManager.Model.Services;
using Spectre.Console;

namespace ProxmoxManager.ConsoleUI.Menus;

public class InstanceMenu
{
    private readonly ProxmoxResourceManagerService _service;

    public InstanceMenu(ProxmoxResourceManagerService service)
    {
        _service = service;
    }
    
    public void Show()
    {
        ConsoleDisplayHelper.ShowInstanceInfo(_service.GetNodeStatus());
    }
}
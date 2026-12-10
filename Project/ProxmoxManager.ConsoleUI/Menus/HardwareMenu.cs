using ProxmoxManager.ConsoleUI.Helpers;
using ProxmoxManager.Model.Services;
using Spectre.Console;

namespace ProxmoxManager.ConsoleUI.Menus;

public class HardwareMenu
{
    private readonly ProxmoxResourceManagerService _service;

    public HardwareMenu(ProxmoxResourceManagerService service)
    {
        _service = service;
    }
    
    public void Show()
    {
        ConsoleDisplayHelper.ShowHardwareInfo(_service.GetNodeStatus());
    }
}
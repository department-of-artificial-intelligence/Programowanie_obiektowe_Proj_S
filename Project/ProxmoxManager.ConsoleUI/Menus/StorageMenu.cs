using ProxmoxManager.ConsoleUI.Helpers;
using ProxmoxManager.Model.Services;

namespace ProxmoxManager.ConsoleUI.Menus;

public class StorageMenu
{
    private readonly ProxmoxResourceManagerService _service;

    public StorageMenu(ProxmoxResourceManagerService service)
    {
        _service = service;
    }
    
    public void Show()
    {
        ConsoleDisplayHelper.ShowStorageInfo(_service.GetNodeStatus());
    }
}
using ProxmoxManager.ConsoleUI.Helpers;
using ProxmoxManager.Model.Models.Domain;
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
        bool isRunning = true;
        while (isRunning)
        {
            InstanceMenuOption choice = ConsoleMenuHelper.ShowMenu<InstanceMenuOption>("Instance Menu");

            switch (choice)
            {
                case InstanceMenuOption.ShowInstances:
                    AnsiConsole.Clear();
                    ConsoleDisplayHelper.ShowGroupedInstances(_service.GetInstancesGroupedByType());
                    break;
                case InstanceMenuOption.EditInstance:
                    AnsiConsole.Clear();
                    EditInstance();
                    break;
                case InstanceMenuOption.CreateInstance:
                    AnsiConsole.Clear();
                    CreateInstance();
                    break;
                case InstanceMenuOption.DeleteInstance:
                    AnsiConsole.Clear();
                    DeleteInstance();
                    break;
                case InstanceMenuOption.ToggleInstanceState:
                    AnsiConsole.Clear();
                    ToggleInstanceState();
                    break;
                case InstanceMenuOption.Back:
                    isRunning = false;
                    break;
            }
        }
    }
    private void EditInstance()
    {
        var instances = _service.GetInstancesGroupedByType()
            .SelectMany(group => group)
            .ToList();

        if (!instances.Any())
        {
            ConsoleDisplayHelper.ShowInstanceUpdateResult(false, 0);
            return;
        }
        var instance = ConsoleInputHelper.ReadInstance("Select instance to edit", instances);

        AnsiConsole.Clear();
        
        int ramMb = ConsoleInputHelper.ReadInt($"New Ram (current: {instance.AllocatedRamMb} MB): ",1);
        int cores = ConsoleInputHelper.ReadInt($"New Cores (current: {instance.AllocatedCores}): ",1);
        int diskSizeGb = ConsoleInputHelper.ReadInt($"New Disk Size (current: {instance.DiskSizeGb} GB): ",1);

        bool success = _service.UpdateInstance(instance.VmId, ramMb, cores, diskSizeGb);
        
        ConsoleDisplayHelper.ShowInstanceUpdateResult(success, instance.VmId);
    }
    private void CreateInstance()
    {
        ConsoleDisplayHelper.ShowAvailableResources(_service.GetNodeStatus());
        InstanceType type = ConsoleInputHelper.ReadChoice("Select instance type", Enum.GetValues<InstanceType>());
        
        int vmId = ConsoleInputHelper.ReadInt("New VM ID: ", 1);
        string name = ConsoleInputHelper.ReadString("New VM Name: ");

        int ramMb = ConsoleInputHelper.ReadInt("New Ram (current: 0 MB): ",1);
        int cores = ConsoleInputHelper.ReadInt("New Cores (current: 0): ",1);
        int diskSizeGb = ConsoleInputHelper.ReadInt("New Disk Size (current: 0 GB): ",1);

        bool isRunning = ConsoleInputHelper.ReadBool("Is running? (current: false): ");

        string osTemplate = "";
        bool unprivilaged = true;

        if (type == InstanceType.Container)
        {
            var template = ConsoleInputHelper.ReadLxcTemplate("Select OS Template: ", _service.LxcTemplates);
            osTemplate = template.TemplateName;
            unprivilaged = template.Unprivilaged;
        }
        
        bool success = _service.CreateInstance(type, vmId, name, ramMb, cores, diskSizeGb, isRunning, osTemplate, unprivilaged);
        
        ConsoleDisplayHelper.ShowInstanceCreateResult(success, vmId);
    }

    private void DeleteInstance()
    {
        var instances = _service.GetInstancesGroupedByType()
            .SelectMany(group => group)
            .ToList();

        if (!instances.Any())
        {
            ConsoleDisplayHelper.ShowInstanceDeleteResult(false, 0);
            return;
        }
        
        var instance = ConsoleInputHelper.ReadInstance("Select instance to delete: ", instances);
        
        bool confirm = ConsoleInputHelper.ReadBool($"Are you sure you want to delete {instance.Name} ({instance.VmId})?");

        if (!confirm)
        {
            return;
        }

        bool success = _service.DeleteInstance(instance.VmId);

        ConsoleDisplayHelper.ShowInstanceDeleteResult(success, instance.VmId);
    }

    private void ToggleInstanceState()
    {
        var instances = _service.GetInstancesGroupedByType()
            .SelectMany(group => group)
            .ToList();

        if (!instances.Any())
        {
            ConsoleDisplayHelper.ShowNoInstancesFound();
            return;
        }
        
        var instance = ConsoleInputHelper.ReadInstance("Select instance to toggle state: ", instances);
        
        bool confirm = ConsoleInputHelper.ReadBool($"Are you sure you want to {(instance.IsRunning ? "stop" : "start")}" +
                                                   $" {instance.Name} ({instance.VmId})?");
        if (!confirm)
        {
            return;
        }

        bool success = _service.ToggleInstanceState(instance.VmId);

        ConsoleDisplayHelper.ShowInstanceToggleStateResult(success, instance.VmId,!instance.IsRunning);
    }
}
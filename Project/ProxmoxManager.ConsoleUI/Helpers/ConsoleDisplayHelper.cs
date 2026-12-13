using System.Diagnostics;
using ProxmoxManager.Model.Models.Domain;
using Spectre.Console;

namespace ProxmoxManager.ConsoleUI.Helpers;

public class ConsoleDisplayHelper
{
    #region HardwareInfo
    public static void ShowHardwareInfo(ProxmoxNode nodeStatus)
    {
        var hardware = nodeStatus.Hardware;
        Grid grid = new Grid();
        grid.AddColumn();
        grid.AddColumn();
        grid.AddColumn();
        grid.AddColumn();

        var nodeTableInfo = new Table();
        nodeTableInfo.AddColumn("Host Name");
        nodeTableInfo.AddColumn("Kernel Version");
        nodeTableInfo.AddColumn("Uptime");
        
        var cpuInfoTable = new Table();
        cpuInfoTable.AddColumn("Name");
        cpuInfoTable.AddColumn("Cores");
        cpuInfoTable.AddColumn("Threads");
        cpuInfoTable.AddColumn("Frequency");
        
        var ramInfoTable = new Table();
        ramInfoTable.AddColumn("Total");
        ramInfoTable.AddColumn("Used");
        ramInfoTable.AddColumn("Available");

        var rootFsTable = new Table();
        rootFsTable.AddColumn("Total");
        rootFsTable.AddColumn("Used");
        // rootFsTable.AddColumn("Available");
        
        grid.AddRow(
            new Panel(nodeTableInfo)
                .Header("[bold]Node[/]",Justify.Center)
                .NoBorder(),
            new Panel(cpuInfoTable)
                .Header("[bold]CPU[/]",Justify.Center)
                .NoBorder(),
            new Panel(ramInfoTable)
                .Header("[bold]RAM[/]",Justify.Center)
                .NoBorder(),
            new Panel(rootFsTable)
                .Header("[bold]Root FS[/]",Justify.Center)
                .NoBorder()
        );

        nodeTableInfo.AddRow(
            nodeStatus.NodeName,
            hardware.KernelVersion,
            hardware.UptimeSeconds.ToString()
        );
        
        cpuInfoTable.AddRow(
            hardware.CpuModel, 
            hardware.TotalCores.ToString(), 
            hardware.TotalThreads.ToString(), 
            hardware.CpuFrequencyMhz.ToString()
            );
        
        ramInfoTable.AddRow(
            hardware.TotalRamMb.ToString(),
            nodeStatus.GetAllocatedRamMb().ToString(),
            nodeStatus.GetAvailableRamMb().ToString()
            );
        
        rootFsTable.AddRow(
            nodeStatus.RootFsTotalCapacityGb.ToString(),
            nodeStatus.RootFsUsedCapacityGb.ToString()
            );

        AnsiConsole.Write(grid);
    }
    #endregion
    #region InstanceInfo
    public static void ShowGroupedInstances(IEnumerable<IGrouping<string, VirtualInstance>> groups)
    {
        Grid grid = new();
        grid.AddColumn();
        grid.AddColumn();
        var panels = groups.Select(group =>
        {
            Table table = new();
            table.AddColumn("VMID");
            table.AddColumn("Name");
            table.AddColumn("RAM");
            table.AddColumn("Available Threads");
            table.AddColumn("Disk Size");
            table.AddColumn("Status");

            foreach (var instance in group)
            {
                table.AddRow(
                    instance.VmId.ToString(),
                    instance.Name,
                    $"{instance.AllocatedRamMb} MB",
                    instance.AllocatedCores.ToString(),
                    $"{instance.DiskSizeGb} GB",
                    instance.IsRunning ? "[green]Running[/]" : "[red]Stopped[/]"
                );
            }

            return new Panel(table)
                .Header($"[bold]{group.Key}[/]", Justify.Center)
                .NoBorder();
        }).ToList();
        grid.AddRow(panels.ToArray());
        AnsiConsole.Write(grid);
    }
    #endregion
    #region StorageInfo
    public static void ShowStorageInfo(ProxmoxNode nodeStatus)
    {
        var storage = nodeStatus.StoragePools;
        Grid grid = new Grid();
        grid.AddColumn();

        var storageTable = new Table();
        storageTable.AddColumn("Name");
        storageTable.AddColumn("Type");
        storageTable.AddColumn("Total Gb");
        storageTable.AddColumn("Used Gb");
        storageTable.AddColumn("Available Gb");
        storageTable.AddColumn("Status");
        
        grid.AddRow(
            new Panel(storageTable)
                .Header("[bold]Storage Pools[/]", Justify.Center)
                .NoBorder()
        );
        
        storage.ForEach(x => storageTable.AddRow(
            x.Name,
            x.Type,
            x.TotalCapacityGb.ToString(),
            x.UsedCapacityGb.ToString(),
            x.AvailableCapacityGb.ToString(),
            x.Status.ToString()
            )
        );

        AnsiConsole.Write(new Align(grid, HorizontalAlignment.Center));
    }

    public static void ShowStorageContents(StoragePools storage)
    {
        AnsiConsole.MarkupLine($"[bold yellow]Storage Contents[/]");

        if (storage.Contents.Count == 0)
        {
            AnsiConsole.MarkupLine($"[bold yellow]No storage contents found.[/]");
            return;
        }

        var table = new Table();

        table.AddColumn("VmId");
        table.AddColumn("Volume ID");
        table.AddColumn("Content Type");
        table.AddColumn("Size GB");

        foreach (var content in storage.Contents)
        {
            table.AddRow(
                content.VmId?.ToString() ?? "-",
                content.VolumeId,
                content.ContentType,
                content.SizeGb.ToString()
                );
        }
        
        AnsiConsole.Write(table);
    }
    #endregion
    #region EditInstance
    public static void ShowInstanceUpdateResult(bool success, int vmId)
    {
        if (success)
        {
            AnsiConsole.MarkupLine($"[green]Instance {vmId} updated successfully.[/]");
        }
        else
        {
            AnsiConsole.MarkupLine($"[red]Failed to update instance {vmId}.[/]");
        }
    }

    public static VirtualInstance ReadInstance(string title, IEnumerable<VirtualInstance> instances)
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<VirtualInstance>()
                .Title(title)
                .PageSize(10)
                .HighlightStyle(new Style(Color.Green))
                .MoreChoicesText("[grey](Move up and down to reveal more options)[/]")
                .UseConverter(instance => 
                    $"{instance.VmId} | {instance.Name} | {instance.GetType().Name}")
                .AddChoices(instances)
        );
    }
    #endregion
    #region CreateInstance
    public static void ShowInstanceCreateResult(bool success, int vmId)
    {
        if (success)
        {
            AnsiConsole.MarkupLine($"[green]Instance {vmId} created successfully.[/]");
        }
        else
        {
            AnsiConsole.MarkupLine($"[red]Failed to create instance {vmId}.[/]");
        }
    }
    #endregion
    #region DeleteInstance

    public static void ShowInstanceDeleteResult(bool success, int vmId)
    {
        if (success)
        {
            AnsiConsole.MarkupLine($"[green]Instance {vmId} deleted successfully.[/]");
        }
        else
        {
            AnsiConsole.MarkupLine($"[red]Failed to delete instance {vmId}.[/]");
        }
    }
    #endregion
    #region AvailableResources
    public static void ShowAvailableResources(ProxmoxNode node)
    {
        var table = new Table();
        
        table.AddColumn("Resource");
        table.AddColumn("Available");
        
        table.AddRow("RAM", $"{node.GetAvailableRamMb()} MB");
        table.AddRow("CPU Threads", node.GetAvailableThreads().ToString());
        table.AddRow("Disk",$"{node.GetAvailableDiskGb()} GB");
        
        AnsiConsole.Write(table);
    }
    #endregion
    #region InstanceState
    public static void ShowNoInstancesFound()
    {
        AnsiConsole.MarkupLine("[yellow]No instances found.[/]");
    }
    public static void ShowInstanceToggleStateResult(bool success, int vmId, bool isRunning)
    {
        if (!success)
        {
            AnsiConsole.MarkupLine($"[red]Failed to {(isRunning ? "stop" : "start")} instance {vmId}.[/]");
        }
        else
        {
            AnsiConsole.MarkupLine($"[green]Instance {vmId} {(isRunning ? "stopped" : "started")} successfully.[/]");
        }
        string state = isRunning ? "Stopped" : "Running";
        
        AnsiConsole.MarkupLine($"[green]Instance {vmId} is now {state}[/]");
    }
    #endregion
}
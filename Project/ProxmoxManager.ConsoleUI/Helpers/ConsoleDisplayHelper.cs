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
    public static void ShowInstanceInfo(ProxmoxNode nodeStatus)
    {
        var instance = nodeStatus.Instances;
        Grid grid = new Grid();
        grid.AddColumn();

        var vmTable = new Table()
            .Caption("[italic]100+ Virtual Machine | 200+ LXC Containers[/]");
        vmTable.AddColumn("VM ID");
        vmTable.AddColumn("Name");
        vmTable.AddColumn("Allocated Cores");
        vmTable.AddColumn("Allocated RamMb");
        vmTable.AddColumn("Disk Size Gb");
        vmTable.AddColumn("Status");

        grid.AddRow(
            new Panel(vmTable)
                .Header("[bold]Virtual Machines & Containers[/]",Justify.Center)
                .NoBorder()
        );
        
        instance.ForEach(x => vmTable.AddRow(
            x.VmId.ToString(),
            x.Name,
            x.AllocatedCores.ToString(),
            x.AllocatedRamMb.ToString(),
            x.DiskSizeGb.ToString(),
            x.IsRunning.ToString()
            )
        );
        
        AnsiConsole.Write(new Align(grid, HorizontalAlignment.Center));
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
    #endregion
    
}
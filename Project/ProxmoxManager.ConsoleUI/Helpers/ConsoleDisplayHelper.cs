using ProxmoxManager.Model.Models.Domain;
using Spectre.Console;

namespace ProxmoxManager.ConsoleUI.Helpers;

public class ConsoleDisplayHelper
{
    public static void ShowHardwareInfo(ProxmoxNode nodeStatus)
    {
        var _hardware = nodeStatus.Hardware;
        Grid grid = new Grid();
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
        
        grid.AddRow(
            new Panel(nodeTableInfo)
                .Header("[bold]Node[/]")
                .NoBorder(),
            new Panel(cpuInfoTable)
                .Header("[bold]CPU[/]")
                .NoBorder(),
            new Panel(ramInfoTable)
                .Header("[bold]RAM[/]")
                .NoBorder()
        );

        nodeTableInfo.AddRow(
            nodeStatus.NodeName,
            _hardware.KernelVersion,
            _hardware.UptimeSeconds.ToString()
        );
        
        cpuInfoTable.AddRow(
            _hardware.CpuModel, 
            _hardware.TotalCores.ToString(), 
            _hardware.TotalThreads.ToString(), 
            _hardware.CpuFrequencyMhz.ToString()
            );
        
        ramInfoTable.AddRow(
            _hardware.TotalRamMb.ToString(),
            nodeStatus.GetAllocatedRamMb().ToString(),
            nodeStatus.GetAvailableRamMb().ToString()
            );

        AnsiConsole.Write(new Align(grid, HorizontalAlignment.Center));
    }
}
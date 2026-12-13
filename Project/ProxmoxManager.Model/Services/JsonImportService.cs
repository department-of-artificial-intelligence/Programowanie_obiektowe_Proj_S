using System.Text.Json;
using ProxmoxManager.Model.Models.Domain;
using ProxmoxManager.Model.Models.DTOs;

namespace ProxmoxManager.Model.Services;

public class JsonImportService
{
    public SnapshotDto? DeserializeSnapshot(string rawJson)
    {
        if (string.IsNullOrWhiteSpace(rawJson))
            return null;
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        return JsonSerializer.Deserialize<SnapshotDto>(rawJson,options);
    }
    public bool ImportStatus(string rawJson,ProxmoxNode node)
    {
        var snapshotDto = DeserializeSnapshot(rawJson);
        if (snapshotDto?.NodeStatus == null)
            return false;
        
        var statusDto = snapshotDto.NodeStatus;
        node.UpdateNodeName(statusDto.Hostname);
        node.UpdateIsConnected(true);

        if (statusDto.CpuInfo != null && statusDto.MemoryInfo != null)
        {
            node.UpdateHardwareSpecs(
                cpuModel:statusDto.CpuInfo.Model,
                coreCount:statusDto.CpuInfo.CoreCount,
                threads:statusDto.CpuInfo.Threads,
                ramMb:statusDto.MemoryInfo.TotalRamMb,
                cpuFrequencyMhz: statusDto.CpuInfo.Mhz
            );
        }
        if(statusDto.RootFs != null)
        {
            node.UpdateRootFs(
                statusDto.RootFs.TotalCapacityGb, 
                statusDto.RootFs.UsedCapacityGb
            );
        }
        if(statusDto.SystemInfo != null)
        {
            node.UpdateSystemInfo(
                statusDto.SystemInfo.KVersion,
                statusDto.SystemInfo.UptimeSeconds
            );
        }
        return true;
    }
    public bool ImportInstances(string rawJson,ProxmoxNode node)
    {
        var snapshotDto = DeserializeSnapshot(rawJson);
        if (snapshotDto?.BaselineInstances == null)
            return false;
        
        var vmInstance = snapshotDto.BaselineInstances.VirtualMachines;
        var lxcContainer = snapshotDto.BaselineInstances.LxcContainers;
        foreach (var vmDto in vmInstance)
        {
            var vm = new VirtualMachine();

            vm.ConfigureVirtualInstance(
                vmId: vmDto.Vmid,
                name: vmDto.Name,
                ramMb: vmDto.RamMb,
                cores: vmDto.Cores,
                diskSizeGb: (int)(vmDto.MaxDisk / (1024L * 1024 * 1024)),
                isRunning: vmDto.Status == "running"
            );
            vm.ConfigureVirtualMachine(enableQemuAgent: vmDto.EnableQemuAgent,mountedIsoFile: vmDto.MountedIso);
            if (!node.Instances.Any(i => i.VmId == vm.VmId))
            {
                node.AddInstance(vm);
            }
        }

        foreach (var vmDto in lxcContainer)
        {
            var lxc = new LxcContainer();

            lxc.ConfigureVirtualInstance(
                vmId: vmDto.Vmid,
                name: vmDto.Name,
                ramMb: vmDto.RamMb,
                cores: vmDto.Cores,
                diskSizeGb: (int)(vmDto.MaxDisk / (1024L * 1024 * 1024)),
                isRunning: vmDto.Status == "running"
            );

            lxc.ConfigureContainer(osTemplate: vmDto.OsTemplate, unprivileged: vmDto.Unprivileged);
            if (!node.Instances.Any(i => i.VmId == lxc.VmId))
            {
                node.AddInstance(lxc);
            }
        }
        return true;
    }
    public bool ImportStorage(string rawJson,ProxmoxNode node)
    {
        var snapshotDto = DeserializeSnapshot(rawJson);
        if(snapshotDto?.Storage == null) 
            return false;

        foreach (var storage in snapshotDto.Storage)
        {
            var name = storage.Storage ?? string.Empty;
            var pool = node.StoragePools.FirstOrDefault(p => p.Name == name);
            if (pool == null)
            {
                pool = new StoragePools();
                node.AddStoragePool(pool);
            }
            pool.UpdateStoragePools(
                name: name,
                type: storage.Type ?? string.Empty,
                contents: storage.Contents,
                totalCapacityGb: storage.TotalCapacityGb,
                usedCapacityGb: storage.UsedCapacityGb,
                availableCapacityGb: storage.AvailableCapacityGb,
                status: storage.Status ?? string.Empty
            );
        }
        return true;
    }
    public bool ImportTemplates(string rawJson,
        out List<VirtualMachineTemplateDto> vmTemplates,
        out List<LxcContainerTemplateDto> lxcTemplates)
    {
        vmTemplates = [];
        lxcTemplates = [];
        var snapshotDto = DeserializeSnapshot(rawJson);
        if(snapshotDto?.Templates == null) 
            return false;
        
        vmTemplates = snapshotDto.Templates.VirtualMachines;
        lxcTemplates = snapshotDto.Templates.LxcContainers;
        
        return true;
    }
}
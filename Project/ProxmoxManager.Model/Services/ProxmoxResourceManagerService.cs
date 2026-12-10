using System.Text.Json;
using ProxmoxManager.Model.Models.DTOs;
using ProxmoxManager.Model.Models.Domain;

namespace ProxmoxManager.Model.Services;

public class ProxmoxResourceManagerService
{
    public List<VirtualMachineTemplateDto> VmTemplates { get; private set; } = [];
    public List<LxcContainerTemplateDto> LxcTemplates { get; private set; } = [];
    public ProxmoxNode Node { get; private set; } = new ProxmoxNode();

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
    public bool ImportStatusFromJson(string rawJson)
    {
        var snapshotDto = DeserializeSnapshot(rawJson);
        if (snapshotDto?.NodeStatus == null)
            return false;
        
        var statusDto = snapshotDto.NodeStatus;
        Node.UpdateNodeName(statusDto.Hostname);
        Node.UpdateIsConnected(true);

        if (statusDto.CpuInfo != null && statusDto.MemoryInfo != null)
        {
            Node.UpdateHardwareSpecs(
                cpuModel:statusDto.CpuInfo.Model,
                coreCount:statusDto.CpuInfo.CoreCount,
                threads:statusDto.CpuInfo.Threads,
                ramMb:statusDto.MemoryInfo.TotalRamMb,
                cpuFrequencyMhz: statusDto.CpuInfo.Mhz
                );
        }
        if(statusDto.RootFs != null)
        {
            Node.UpdateRootFs(
                statusDto.RootFs.TotalCapacityGb, 
                statusDto.RootFs.UsedCapacityGb
                );
        }
        if(statusDto.SystemInfo != null)
        {
            Node.UpdateSystemInfo(
                statusDto.SystemInfo.KVersion,
                statusDto.SystemInfo.UptimeSeconds
                );
        }
        return true;
    }
    public bool ImportInstancesFromJson(string rawJson)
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
            if (!Node.Instances.Any(i => i.VmId == vm.VmId))
            {
                Node.AddInstance(vm);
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
            if (!Node.Instances.Any(i => i.VmId == lxc.VmId))
            {
                Node.AddInstance(lxc);
            }
        }
        return true;
    }
    public bool ImportStorageFromJson(string rawJson)
    {
        var snapshotDto = DeserializeSnapshot(rawJson);
        if(snapshotDto?.Storage == null) 
            return false;

        foreach (var storage in snapshotDto.Storage)
        {
            var name = storage.Storage ?? string.Empty;
            var pool = Node.StoragePools.FirstOrDefault(p => p.Name == name);
            if (pool == null)
            {
                pool = new StoragePools();
                Node.AddStoragePool(pool);
            }
            pool.UpdateStoragePools(
                name: name,
                type: storage.Type ?? string.Empty,
                totalCapacityGb: storage.TotalCapacityGb,
                usedCapacityGb: storage.UsedCapacityGb,
                availableCapacityGb: storage.AvailableCapacityGb,
                status: storage.Status ?? string.Empty
                );
        }
        return true;
    }
    public bool ImportTemplateFromJson(string rawJson)
    {
        var snapshotDto = DeserializeSnapshot(rawJson);
        if(snapshotDto?.Templates == null) 
            return false;
        
        VmTemplates = snapshotDto.Templates.VirtualMachines;
        LxcTemplates = snapshotDto.Templates.LxcContainers;
        
        return true;
    }
    public ProxmoxNode GetNodeStatus()
    {
        return Node;
    }

    public bool CreateInstance(
        InstanceType type,
        int vmId,
        string name,
        int ramMb,
        int cores,
        int diskSizeGb,
        bool isRunning,
        string osTemplate = "",
        bool unprivileged = true)
    {
        if (!Node.IsConnected || Node.Hardware.TotalRamMb == 0)
            return false;
        if (ramMb <= 0 || cores <= 0 || diskSizeGb < 0)
            return false;
        if (cores > Node.GetAvailableCores() || ramMb > Node.GetAvailableRamMb())
            return false;
        if(Node.Instances.Any(i => i.VmId == vmId))
            return false;

        VirtualInstance instance;

        switch (type)
        {
            case InstanceType.VirtualMachine:
                var vm = new VirtualMachine();
                vm.ConfigureVirtualMachine(false, string.Empty);
                instance = vm;
                break;

            case InstanceType.Container:
                if (string.IsNullOrWhiteSpace(osTemplate))
                    return false;
                var lxc = new LxcContainer();
                lxc.ConfigureContainer(osTemplate, unprivileged);
                instance = lxc;
                break;

            default:
                return false;
        }
        instance.ConfigureVirtualInstance(name, vmId, ramMb, cores, diskSizeGb, isRunning);
        Node.AddInstance(instance);
        return true;
    }
}
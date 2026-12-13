using ProxmoxManager.Model.Interfaces;
using ProxmoxManager.Model.Models.DTOs;

namespace ProxmoxManager.Model.Models.Domain;
public class ProxmoxNode : IResourceAllocatable,IMonitorable
{
    public int Id { get; private set; }
    public string NodeName { get; private set; } = string.Empty;
    public bool IsConnected { get; private set; }
    public HardwareSpecs Hardware { get; private set; } = new ();
    public List<StoragePools> StoragePools { get; private set; } = [];
    public List<VirtualInstance> Instances { get; private set; } = [];
    public int RootFsTotalCapacityGb { get; private set; }
    public int RootFsUsedCapacityGb { get; private set; }
    
    public int GetAllocatedRamMb()
    {
        return Instances.Where(i => i.IsRunning).Sum(i => i.AllocatedRamMb);
    }
    public int GetAllocatedThreads()
    {
        return Instances.Sum(i => i.AllocatedCores);
    }
    public int GetAvailableRamMb()
    {
        return Hardware.TotalRamMb - GetAllocatedRamMb();
    }
    public int GetAvailableThreads()
    {
        return Hardware.TotalThreads - GetAllocatedThreads();
    }
    public int GetAvailableDiskGb()
    {
        return StoragePools.Sum(storage => storage.AvailableCapacityGb);
    }
    public bool GetHealthStatus()
    {
        return IsConnected && GetAllocatedRamMb() <= Hardware.TotalRamMb;
    }
    public void UpdateNodeName(string newName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newName,nameof(NodeName));
        NodeName = newName.Trim();
    }
    public void UpdateIsConnected(bool isConnected)
    {
        IsConnected = isConnected;
    }
    public void UpdateHardwareSpecs(string cpuModel, int coreCount,int threads, int ramMb, double cpuFrequencyMhz)
    {
        Hardware.UpdateHardwareSpecs(cpuModel,coreCount,threads,ramMb,cpuFrequencyMhz);
    }
    public void UpdateSystemInfo(string kernelVersion,long uptime)
    {
        Hardware.UpdateSystemInfo(kernelVersion,uptime);
    }
    public void UpdateStoragePools(string name,string type,List<StorageContentDto> contents, int totalCapacityGb, 
        int usedCapacityGb, int availableCapacityGb, string status)
    {
        StoragePools.ForEach(p => p.UpdateStoragePools(name,type,contents,totalCapacityGb, usedCapacityGb, availableCapacityGb, status));
    }
    public void UpdateRootFs(int totalCapacityGb, int usedCapacityGb)
    {
        RootFsTotalCapacityGb = totalCapacityGb;
        RootFsUsedCapacityGb = usedCapacityGb;
    }
    public void AddStoragePool(StoragePools storage)
    {
        ArgumentNullException.ThrowIfNull(storage);
        StoragePools.Add(storage);
    }
    public void AddInstance(VirtualInstance instance)
    {
        ArgumentNullException.ThrowIfNull(instance);
        Instances.Add(instance);
    }
}
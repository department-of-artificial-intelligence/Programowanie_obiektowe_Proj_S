using ProxmoxManager.Model.Interfaces;
using ProxmoxManager.Model.Models.Domain;

namespace ProxmoxManager.Model.Services;

public class InstanceService
{
    private readonly ProxmoxNode _node;
    private readonly IInstanceRepository _repository;
    public InstanceService(ProxmoxNode node, IInstanceRepository repository)
    {
        _node = node;
        _repository = repository;
    }
    public bool UpdateInstance(int vmId, int ramMb, int cores, int diskSizeGb)
    {
        var instance = _repository.GetByVmId(vmId);
        
        if(instance == null) return false;
        
        int availableRam = _node.GetAvailableRamMb() + instance.AllocatedRamMb;
        int availableCores = _node.GetAvailableThreads() + instance.AllocatedCores;
        Console.WriteLine($"Total cores: {_node.Hardware.TotalCores}");
        Console.WriteLine($"Allocated cores: {_node.GetAllocatedThreads()}");

        foreach (var item in _node.Instances.Where(i => i.IsRunning))
        {
            Console.WriteLine(
                $"VMID: {item.VmId}, Name: {item.Name}, Cores: {item.AllocatedCores}");
        }
        
        if(ramMb <= 0 || cores <= 0 || diskSizeGb < 0) return false;
        if(ramMb > availableRam || cores > availableCores) return false;
        
        instance.UpdateResources(ramMb, cores, diskSizeGb);
        
        _repository.Update(instance);
        _repository.SaveChanges();
        return true;
    }
    public IEnumerable<IGrouping<string, VirtualInstance>> GetInstancesGroupedByType()
    {
        return _repository.GetAll().GroupBy(instance => 
            instance switch
            {
                VirtualMachine => "Virtual Machine",
                LxcContainer => "LXC Container",
                _ => "Unknown"
            });
    }
    public bool ToggleInstanceState(int vmId)
    {
        var instance = _repository.GetByVmId(vmId);
        if(instance == null) return false;
        instance.ToggleState();
        
        _repository.Update(instance);
        _repository.SaveChanges();
        return true;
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
        if (!_node.IsConnected || _node.Hardware.TotalRamMb == 0)
            return false;
        if (ramMb <= 0 || cores <= 0 || diskSizeGb < 0)
            return false;
        if (cores > _node.GetAvailableThreads() || ramMb > _node.GetAvailableRamMb())
            return false;
        if(_node.Instances.Any(i => i.VmId == vmId))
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
        _repository.Add(instance);
        _repository.SaveChanges();
        
        _node.AddInstance(instance);
        return true;
    }
    public bool DeleteInstance(int vmId)
    {
        var instance = _repository.GetByVmId(vmId);
        if(instance == null) return false;
        
        _repository.Delete(instance);
        _repository.SaveChanges();
        
        _node.Instances.Remove(instance);
        
        return true;
    }

    public void SaveImportedInstance()
    {
        foreach (var instance in _node.Instances)
        {
            if(_repository.GetByVmId(instance.VmId) == null) _repository.Add(instance);
        }
        _repository.SaveChanges();
    }
}
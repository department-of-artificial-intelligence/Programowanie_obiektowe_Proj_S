using ProxmoxManager.Model.Data;
using ProxmoxManager.Model.Interfaces;
using ProxmoxManager.Model.Models.DTOs;
using ProxmoxManager.Model.Models.Domain;

namespace ProxmoxManager.Model.Services;

public class ProxmoxResourceManagerService
{
    public List<VirtualMachineTemplateDto> VmTemplates { get; private set; } = [];
    public List<LxcContainerTemplateDto> LxcTemplates { get; private set; } = [];
    public ProxmoxNode Node { get; private set; } = new ProxmoxNode();
    
    private readonly ProxmoxDbContext _dbContext;
    private readonly JsonImportService _jsonImportService = new();
    private readonly InstanceService _instanceService;
    public readonly IInstanceRepository InstanceRepository;
    public ProxmoxResourceManagerService(ProxmoxDbContext dbContext)
    {
        _dbContext = dbContext;
        InstanceRepository = new InstanceRepository(_dbContext);
        _instanceService = new InstanceService(Node, InstanceRepository);
    }
    public bool ImportStatusFromJson(string rawJson)
    {
        return _jsonImportService.ImportStatus(rawJson, Node);
    }
    public bool ImportInstancesFromJson(string rawJson)
    {
        if (!_jsonImportService.ImportInstances(rawJson, Node)) return false;
        _instanceService.SaveImportedInstance();
        
        return true;
    }
    public bool ImportStorageFromJson(string rawJson)
    {
        return _jsonImportService.ImportStorage(rawJson,Node);
    }
    public bool ImportTemplateFromJson(string rawJson)
    {
        if (!_jsonImportService.ImportTemplates(
                rawJson,
                out var vmTemplates,
                out var lxcTemplates))
            return false;

        VmTemplates = vmTemplates;
        LxcTemplates = lxcTemplates;

        return true;
    }
    public bool UpdateInstance(int vmId, int ramMb, int cores, int diskSizeGb)
    {
        return _instanceService.UpdateInstance(vmId, ramMb, cores, diskSizeGb);
    }
    public IEnumerable<IGrouping<string, VirtualInstance>> GetInstancesGroupedByType()
    {
        return _instanceService.GetInstancesGroupedByType();
    }
    public bool ToggleInstanceState(int vmId)
    {
        return _instanceService.ToggleInstanceState(vmId);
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
        return _instanceService.CreateInstance(
            type, vmId, name, ramMb, cores, diskSizeGb,
            isRunning, osTemplate, unprivileged);
    }
    public bool DeleteInstance(int vmId)
    {
        return _instanceService.DeleteInstance(vmId);
    }
    public ProxmoxNode GetNodeStatus()
    {
        return Node;
    } 
}
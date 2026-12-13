using ProxmoxManager.Model.Interfaces;
using ProxmoxManager.Model.Models.Domain;

namespace ProxmoxManager.Model.Data;

public class InstanceRepository : IInstanceRepository
{
    private readonly ProxmoxDbContext _dbContext;

    public InstanceRepository(ProxmoxDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public List<VirtualInstance> GetAll()
    {
        return _dbContext.Instances.ToList();
    }

    public VirtualInstance? GetByVmId(int vmId)
    {
        return _dbContext.Instances
            .FirstOrDefault(i => i.VmId == vmId);
    }
    public void Add(VirtualInstance instance)
    {
        _dbContext.Instances.Add(instance);
    }
    public void Update(VirtualInstance instance)
    {
        _dbContext.Instances.Update(instance);
    }
    public void Delete(VirtualInstance instance)
    {
        _dbContext.Instances.Remove(instance);
    }

    public void SaveChanges()
    {
        _dbContext.SaveChanges();
    }
}
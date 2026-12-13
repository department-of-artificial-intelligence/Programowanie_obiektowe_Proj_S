using ProxmoxManager.Model.Models.Domain;

namespace ProxmoxManager.Model.Interfaces;

public interface IInstanceRepository
{
    List<VirtualInstance> GetAll();
    VirtualInstance? GetByVmId(int vmId);
    void Add(VirtualInstance instance);
    void Update(VirtualInstance instance);
    void Delete(VirtualInstance instance);
    void SaveChanges();
}
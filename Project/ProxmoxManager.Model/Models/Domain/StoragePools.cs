using ProxmoxManager.Model.Models.DTOs;

namespace ProxmoxManager.Model.Models.Domain;

public class StoragePools
{
    public string Name { get; private set; } = string.Empty;
    public string Type { get; private set; } = string.Empty;
    public List<StorageContentDto> Contents { get; private set; } = [];
    public int TotalCapacityGb { get; private set; }
    public int UsedCapacityGb { get; private set; }
    public int AvailableCapacityGb { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public int ProxmoxNodeId { get; private set; }
    
    public void UpdateStoragePools(string name, string type,List<StorageContentDto> contents,int totalCapacityGb, int usedCapacityGb, int availableCapacityGb, string status)
    {
        Name = name;
        Type = type;
        Contents = contents;
        TotalCapacityGb = totalCapacityGb;
        UsedCapacityGb = usedCapacityGb;
        AvailableCapacityGb = availableCapacityGb;
        Status = status;
    }
}
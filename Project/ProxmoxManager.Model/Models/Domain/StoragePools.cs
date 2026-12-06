namespace ProxmoxManager.Model.Models.Domain;

public class StoragePools
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Type { get; private set; } = string.Empty;
    public int TotalCapacityGb { get; private set; }
    public int UsedCapacityGb { get; private set; }
    public int AvailableCapacityGb { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public int ProxmoxNodeId { get; private set; }
    
    public void UpdateStoragePools(string name, string type,int totalCapacityGb, int usedCapacityGb, int availableCapacityGb, string status)
    {
        Name = name;
        Type = type;
        TotalCapacityGb = totalCapacityGb;
        UsedCapacityGb = usedCapacityGb;
        AvailableCapacityGb = availableCapacityGb;
        Status = status;
    }
    public void UpdateRootFs(int totalCapacityGb, int usedCapacityGb)
    {
        TotalCapacityGb = totalCapacityGb;
        UsedCapacityGb = usedCapacityGb;
    }
}
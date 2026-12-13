namespace Exchange.Model.DataModels;

public class Network
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NIP { get; set; } = string.Empty;
    public List<Branch> Branches { get; set; } = [];
    public List<NetworkAdmin> Administrators { get; set; } = [];
}

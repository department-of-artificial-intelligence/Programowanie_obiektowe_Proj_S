namespace Exchange.Model.DataModels;

public class Customer
{
    public int Id { get; set; }
    public string FullName {  get; set; } = string.Empty;   
    public string DocumentNumber { get; set; } = string.Empty;
}

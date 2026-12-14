namespace DomowyBudzet.Model.DataModels;

public class Category {
    public int Id { get; set; }
    public CategoryType Type { get; set; } = CategoryType.Other;

    public ICollection<Transaction> Transactions { get; set; } = [];

    public override string ToString() {
        return $"ID: {Id}, Category: {Type}";
    }
}

using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.DTO.Results;

public class CategoryResult {
    public int Id { get; set; }
    public CategoryType Type { get; set; }

    public override string ToString() {
        return $"{Id} - {Type}";
    }
}

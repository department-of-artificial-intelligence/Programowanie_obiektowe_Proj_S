using DomowyBudzet.DTO.Results;
using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.Mapping;

public static class CategoryMapping {
    public static CategoryResult ToDto(this Category obj) {
        return new CategoryResult { Id = obj.Id, Type = obj.Type };
    }
}

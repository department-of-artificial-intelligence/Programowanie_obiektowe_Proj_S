using Exchange.DTO.Results;
using Exchange.Model.DataModels;
using Exchange.Services.Reports;
using System.Transactions;

namespace Exchange.Services.Mapping;

public static class DtoMappings {
    public static TransactionDto ToDto(this Model.DataModels.Transaction t) {
        var exchange = t as CrossExchangeTransaction;

        return new TransactionDto {
            Id = t.Id,
            Type = t.Type,
            Description = t.Describe(),
            ReceiptNumber = t.ReceiptNumber,
            Date = t.Date,
            ForeignCurrencyCode = t.ForeignCurrency.Code,
            ForeignAmount = t.ForeignAmount,
            CrossTargetCurrencyCode = exchange?.CrossTargetCurrency.Code,
            CrossTargetAmount = exchange?.CrossTargetAmount,
            AppliedRate = t.AppliedRate,
            ValueInPln = t.ValueInPln,
            BranchId = t.Branch.Id,
            BranchCity = t.Branch.City,
            EmployeeId = t.Employee.Id,
            EmployeeFullName = t.Employee.FullName,
            CustomerId = t.Customer?.Id
        }; 
    }

    public static EmployeeDto ToDto(this Employee e) => new() {
        Id = e.Id,
        FirstName = e.FirstName,
        LastName = e.LastName,
        FullName = e.FullName,
        Email = e.Email,
        Role = e.Role,
        BranchId = e.Branch?.Id,
        BranchCity = e.Branch?.City,
        TransactionLimitPln = e.TransactionLimitPln,
        CanManageBranches = e.CanManageBranches,
        CanManageEmployees = e.CanManageEmployees
    };

    public static BranchDto ToDto(this Branch b) => new() {
        Id = b.Id,
        Address = b.Address,
        City = b.City
    };

    public static ExchangeRateDto ToDto(this ExchangeRate r) => new() {
        Id = r.Id,
        CurrencyCode = r.Currency.Code,
        BuyRate = r.BuyRate,
        SellRate = r.SellRate,
        EffectiveDate = r.EffectiveDate,
        IsActive = r.IsActive
    };

    public static ReportRowDto ToDto(this ReportRow r) =>
        new(r.Label, r.Count, r.TotalValuePln, r.AverageValuePln);

}

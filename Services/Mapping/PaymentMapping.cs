using Model;
using Services.DTO;

namespace Services.Mapping;

public static class PaymentMapping
{
    public static PaymentDto ToDto(this Payment payment) =>
        new() { Id = payment.Id, CustomerId = payment.CustomerId, Amount = payment.Amount, PaidAt = payment.PaidAt };

    public static Payment ToEntity(this CreatePaymentDto dto) =>
        new() { CustomerId = dto.CustomerId, Amount = dto.Amount };
}

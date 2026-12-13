using Exchange.DTO.DTOs;
using Exchange.DTO.Results;
using Exchange.Model.DataModels;

namespace Exchange.Services.Interfaces;

public interface ITransactionService
{
    TransactionDto BuyCurrency(CreateBuyTransactionDto dto);

    TransactionDto SellCurrency(CreateSellTransactionDto dto);

    TransactionDto ExchangeCrossCurrency(CreateCrossExchangeTransactionDto dto);
}

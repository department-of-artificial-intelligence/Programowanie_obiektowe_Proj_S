using Exchange.Model.DataModels;
using Exchange.Model.Enums;

namespace Exchange.Model.DataModels;

public abstract class Transaction
{
    // ID transakcji
    public int Id { get; set; } 

    // Buy, Sell, CrossExchange
    public abstract TransactionType Type { get; }

    // ----- Waluta obca -----

    // Buy: waluta, którą kantor kupuje
    // Sell: waluta, którą kantor sprzedaje
    // CrossExchange: waluta, którą ODDAJE klient
    public Currency ForeignCurrency { get; set; } = null!;

    // Buy: ile klient oddaje / kantor kupuje
    // Sell: ile klient dostaje / kantor oddaje
    // CrossExchange: ile ODDAJE klient / kantor przyjmuje
    public decimal ForeignAmount { get; set; }

    /*
    // ----- Druga waluta (tylko wymiana) -----

    // Waluta, która DOSTAJE klient
    // Przy Buy i Sell wynosi null
    public Currency? CrossTargetCurrency { get; set; }

    // Ile dostaje klient / wydaje kantor
    // Przy Buy i Sell wynosi null
    public decimal? CrossTargetAmount { get; set; }
    */


    // Kurs użyty w tej transakcji
    // Buy: kurs kupna, Sell: kurs sprzedaży
    // CrossExchange: ile jednostek CrossTargetCurrency wychodzi za 1 jednostkę ForeignCurrency
    public decimal AppliedRate { get; set; }

    // Równowartość operacji w złotówkach
    // Buy i Sell: tyle złoty wydajemy/otrzymujemy
    // CrossExchange: wartość porównawcza (waluta oddana przez klienta przeliczona po kursie kupna)
    public decimal ValueInPln { get; set; }

    // Data transakcji
    public DateTime Date {  get; set; }

    // Numer paragonu
    public string ReceiptNumber { get; set; } = string.Empty;

    public Branch Branch { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
    public Customer? Customer { get; set; }

    public abstract string Describe();
}

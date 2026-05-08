namespace Yourtime.Financial.Domain.Models;
public class Currency
{
    public int Id { get; set; }
    public string Code { get; set; } // ISO 4217 currency code, e.g. "USD", "TWD"
    public string Symbol { get; set; } // Currency symbol, e.g. "$", "NT$"
    public int DecimalPlaces { get; set; } // Number of decimal places, e.g. 2 for USD

    public ICollection<HistoryEntity> HistoryEntries { get; set; }

}
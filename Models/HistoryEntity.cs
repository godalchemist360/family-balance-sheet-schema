namespace Yourtime.Financial.Domain.Models;

public class HistoryEntity 
{
    public string Id { get; set; }
    public HistoryEntityType Type { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string MetaData { get; set; }
    public string? FormAccountId { get; set; }
    public string ToAccountId { get; set; }
    public string BaseAccountId { get; set; }
    public decimal Amount { get; set; }
    public Currency Currency { get; set; }
    public int? Quantity { get; set; }
    public Frequency Frequency { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string CreateBy { get; set; }
    public string? UpdateBy { get; set; }
    public string? DeleteBy { get; set; }
}

public enum Frequency
{
    Daily,// 每日一次
    Weekly,//  每週一次
    Biweekly,// 每兩週一次
    Monthly,// 每月一次
    Quarterly,// 每季一次
    SemiAnnually,// 每半年一次
    Annually// 每年一次
}

public enum HistoryEntityType
{
    Lease, // 租約
    Payment, // 繳款
    Transaction, // 交易
    Income, // 收入
    Expense // 支出
}

public enum Currency
{
    TWD,
    USD,
    EUR,
    JPY,
    GBP,
    AUD,
    CAD,
    CHF,
    CNY,
    HKD
}
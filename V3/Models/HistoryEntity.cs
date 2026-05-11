namespace Yourtime.Financial.Domain.Models;

public class HistoryEntity
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }

    public bool IsOngoing { get; set; }
    public bool Variability { get; set; }
    public bool Sign { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public string? FromAccountId { get; set; }
    public string? ToAccountId { get; set; }
    public string BaseAccountId { get; set; }
    public Account FromAccount { get; set; }
    public Account ToAccount { get; set; }
    public Account BaseAccount { get; set; }
    public string Quantity { get; set; }
    public string Amount { get; set; }
    public int CurrencyId { get; set; }
    public Currency Currency { get; set; }
    public string? InterestRate { get; set; }
    public Frequency? Frequency { get; set; }
    public RepaymentMethod? RepaymentMethod { get; set; }
    public int? GracePeriodMonths { get; set; }
    public List<DateTime>? ExcludedDates { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string CreateBy { get; set; }
    public string? UpdateBy { get; set; }
    public string? DeleteBy { get; set; }
}

public enum Frequency
{
    Daily,//每天
    Weekly,//每周
    Biweekly,//每兩周
    Monthly,//每月
    Quarterly,//每季
    SemiAnnually,//每半年
    Annually//每年
}

public enum RepaymentMethod
{
    EqualPayment,
    EqualPrincipal
}


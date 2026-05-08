namespace Yourtime.Financial.Domain.Models.JsonValues;

public class BondMetadata
{
    public CreditRatingSystem CreditRatingSystem { get; set; }
    public string CreditRatingScore { get; set; }
}

public enum CreditRatingSystem
{
    Sp,
    Moodys,
    Fitch
}

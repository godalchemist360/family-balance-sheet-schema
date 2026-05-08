namespace Yourtime.Financial.Domain.Models.JsonValues;

public class FundMetadata
{
    public string Code { get; set; }
    public RiskLevel RiskLevel { get; set; }
}

public enum RiskLevel
{
    RR1,
    RR2,
    RR3,
    RR4,
    RR5
}

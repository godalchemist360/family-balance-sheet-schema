namespace Yourtime.Financial.Domain.Models.JsonValues;

public class RealEstateMetadata
{
    public string Address { get; set; }
    public string FloorAreaSqm { get; set; }
    public RealEstateStatus Status { get; set; }
    public int? BuiltYear { get; set; }
    public string? Developer { get; set; }
}

public enum RealEstateStatus
{
    Active,
    Sold,
    PaidOff,
    Converted
}

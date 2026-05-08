namespace Yourtime.Financial.Domain.Models.JsonValues;

public class RealEstateMetaData
{
    public string? Address { get; set; }
    public int? Area { get; set; } // 單位: 平方公尺
    public int? Bedrooms { get; set; }
    public int? Bathrooms { get; set; }
}
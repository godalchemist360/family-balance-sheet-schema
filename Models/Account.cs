using Yourtime.Financial.Domain.Models.JsonValues;

namespace Yourtime.Financial.Domain.Models;

public class Account
{
    public string Id { get; set; }
    public AccountType Type { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public RealEstateMetaData? RealEstate_MetaData { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; } // 軟刪除標記
    public string CreateBy { get; set; }
    public string? UpdateBy { get; set; }
    public string? DeleteBy { get; set; }
    public List<HistoryEntity> HistoryEntries_FormAccountId { get; set; }
    public List<HistoryEntity> HistoryEntries_ToAccountId { get; set; }
    public List<HistoryEntity> HistoryEntries_BaseAccountId { get; set; }

}

public enum AccountType
{
    
}
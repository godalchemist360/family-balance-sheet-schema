namespace Yourtime.Financial.Domain.Models;

public class Balance
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string CreateBy { get; set; }
    public string? UpdateBy { get; set; }
    public string? DeleteBy { get; set; }
    public ICollection<Account> Accounts { get; set; }
    public ICollection<HistoryEntity> HistoryEntries { get; set; }
}

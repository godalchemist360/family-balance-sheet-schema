
namespace Yourtime.Financial.Domain.Models;

public class Balance
{
    public string Id { get; set; }
    public string Version { get; set; }
    public string UserId { get; set; }
    public ICollection<Account> Accounts { get; set; }
    public ICollection<HistoryEntity> HistoryEntries { get; set; }
}





    
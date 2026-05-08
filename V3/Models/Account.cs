using Yourtime.Financial.Domain.Models.JsonValues;
using Yourtime.Financial.Domain.Models.Enums;

namespace Yourtime.Financial.Domain.Models;

public class Account
{
    public string Id { get; set; }
    public AccountType Type { get; set; }
    public string SubType { get; set; }//要做enum
    public int CountryId { get; set; }
    public Country Country { get; set; }
    public string? YourtimeProductId { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public ICollection<Ownership> Ownership { get; set; }

    public RealEstateMetadata? RealEstateMetadata { get; set; }
    public BondMetadata? BondMetadata { get; set; }
    public FundMetadata? FundMetadata { get; set; }
    public LoanMetadata? LoanMetadata { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string CreateBy { get; set; }
    public string? UpdateBy { get; set; }
    public string? DeleteBy { get; set; }

    public ICollection<HistoryEntity> HistoryEntries_FromAccountId { get; set; }
    public ICollection<HistoryEntity> HistoryEntries_ToAccountId { get; set; }
    public ICollection<HistoryEntity> HistoryEntries_BaseAccountId { get; set; }
    public ICollection<Account> ParentAccounts { get; set; }
    public ICollection<Account> ChildAccounts { get; set; }
}


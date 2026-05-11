using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Yourtime.Financial.Domain.Models;

/// <summary>
/// 一份家庭資產負債表的根節點 (對應 jsonc 根層級)。
/// 一個 User 可擁有多份 Balance (例如不同情境試算)。
/// </summary>
public class Balance
{
    /// <summary>ULID, 26 字元 Crockford Base32 (時間可排序)。</summary>
    [MaxLength(26)]
    public string Id { get; set; } = null!;

    // ----- 擁有者 -----
    [MaxLength(26)]
    public string UserId { get; set; } = null!;
    [ForeignKey(nameof(UserId))]
    public User? OwnerUser { get; set; }

    // ----- audit (system-managed; jsonc 不含這些欄位) -----
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    [MaxLength(26)]
    public string CreateBy { get; set; } = null!;
    [ForeignKey(nameof(CreateBy))]
    public User? CreatedByUser { get; set; }

    [MaxLength(26)]
    public string? UpdateBy { get; set; }
    [ForeignKey(nameof(UpdateBy))]
    public User? UpdatedByUser { get; set; }

    [MaxLength(26)]
    public string? DeleteBy { get; set; }
    [ForeignKey(nameof(DeleteBy))]
    public User? DeletedByUser { get; set; }

    // ----- 子集合 -----
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
    public ICollection<HistoryEntity> HistoryEntries { get; set; } = new List<HistoryEntity>();
}

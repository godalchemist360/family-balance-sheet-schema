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

    /// <summary>
    /// 軟刪除標記。
    /// ⚠ DbContext 必須設 HasQueryFilter(e =&gt; e.DeletedAt == null), 否則查詢會回傳已刪除資料。
    ///   Include 跨 entity 時注意 EF Core 的 query filter 傳遞行為 (filter 不會自動套到 nav);
    ///   報表 / 還原功能要用 IgnoreQueryFilters() 才能看到軟刪除的列。
    /// </summary>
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

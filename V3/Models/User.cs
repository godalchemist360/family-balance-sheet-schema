using System.ComponentModel.DataAnnotations;

namespace Yourtime.Financial.Domain.Models;

/// <summary>
/// 使用者實體。
/// 用途:
///   - 作為 Balance 的擁有者 (Balance.UserId -> User.Id)
///   - 作為各 entity 的 audit 欄位 (CreateBy / UpdateBy / DeleteBy) 的對象
///   - 作為 Ownership.UserId 的對象 (Ownership 為 owned JSON, 不會建立真正的 FK 約束)
/// </summary>
public class User
{
    /// <summary>純 26 字元 ULID, Crockford Base32 (時間可排序)。</summary>
    [MaxLength(26)]
    public string Id { get; set; } = null!;

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    // 反向 navigation (可選, EF 不強制需要)
    public ICollection<Balance> OwnedBalances { get; set; } = new List<Balance>();
}

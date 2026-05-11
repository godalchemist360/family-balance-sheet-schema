using System.ComponentModel.DataAnnotations;

namespace Yourtime.Financial.Domain.Models.JsonValues;

/// <summary>
/// 持有人 (覆寫式: 過戶 / 贈與直接覆寫整個列表)。
///
/// EF mapping: 將以 OwnsMany().ToJson() 存成 JSON array column。
///   b.OwnsMany(a =&gt; a.Ownership, n =&gt; n.ToJson());
///
/// 注意:
///   - UserId 在 JSON 內為純字串, 不會建立 FK 約束 (owned JSON 限制)
///   - 整體驗證 (sum of share == 1.0) 在 service 層做, 不在 EF 層
///   - share 為 decimal as string (jsonc 慣例)
/// </summary>
public class Ownership
{
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    /// <summary>持分比例 (decimal as string, 例如 "0.50"); 同 account 內所有 ownership 的 share 總和應為 1.0。</summary>
    [MaxLength(20)]
    public string Share { get; set; } = null!;

    /// <summary>對應 User.Id (26 字元 ULID); owned JSON 內不能建 FK, 請在 service 層做存在性驗證。</summary>
    [MaxLength(26)]
    public string? UserId { get; set; }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Yourtime.Financial.Domain.Models;

/// <summary>
/// Account 之間的父子關聯 (顯式 join entity)。
///
/// 設計決策: 使用顯式 join entity (而非 EF skip navigation), 理由:
///   - 關聯本身可能需要 audit / metadata (e.g. 預售屋 → 成屋 的 converted_at 時間)
///   - 同一對 (parent, child) 可能有多種語意, 之後可加 RelationKind 欄位
///   - migration / debugging 時 table 結構清楚, 不會被 EF 自動 join table 雜湊命名混淆
///
/// ⚠ Audit 政策 (已拍板): 採「硬刪除」, 不加 UpdatedAt / DeletedAt / CreateBy / UpdateBy / DeleteBy。
///   理由:
///     - parent-child 關係本身是事實對應, 取消就是物理上不再存在
///       (e.g. 預售屋未交屋取消轉換 = 那個 mapping 從來不該存在)
///     - 兩端 Account 各自走軟刪除已足以保留歷史; mapping 不需重複軟刪除
///     - 若日後需要保留歷史對應 (例: 看「曾經有過的轉換」), 改用以下擴充而非加 DeletedAt:
///         * RelationKind 欄位 (e.g. "converted_from" / "collateral_of")
///         * EndedAt 欄位 (關係終止日, null = 仍有效)
///     - 目前驗證階段不需要, 保持結構單純。
///
/// 典型使用情境:
///   - 預售屋 (presale) → 成屋 (existing_house) 交屋後的轉換對應
///   - 一筆貸款 (loan) → 多個物件 (real_estate) 的共同抵押關係 (若日後需要)
///
/// 必須加的 Fluent API (寫 DbContext 時):
///   modelBuilder.Entity&lt;AccountMapping&gt;(b =&gt; {
///       b.HasOne(m =&gt; m.ParentAccount)
///        .WithMany(a =&gt; a.ChildMappings)
///        .HasForeignKey(m =&gt; m.ParentAccountId)
///        .OnDelete(DeleteBehavior.Restrict); // 避免父被刪時連鎖
///       b.HasOne(m =&gt; m.ChildAccount)
///        .WithMany(a =&gt; a.ParentMappings)
///        .HasForeignKey(m =&gt; m.ChildAccountId)
///        .OnDelete(DeleteBehavior.Restrict);
///       b.HasIndex(m =&gt; new { m.ParentAccountId, m.ChildAccountId }).IsUnique();
///   });
/// </summary>
public class AccountMapping
{
    /// <summary>ULID, 26 字元。</summary>
    [MaxLength(26)]
    public string Id { get; set; } = null!;

    [MaxLength(26)]
    public string ParentAccountId { get; set; } = null!;
    [ForeignKey(nameof(ParentAccountId))]
    public Account ParentAccount { get; set; } = null!;

    [MaxLength(26)]
    public string ChildAccountId { get; set; } = null!;
    [ForeignKey(nameof(ChildAccountId))]
    public Account ChildAccount { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace Yourtime.Financial.Domain.Models;

/// <summary>
/// 國家對照表 (lookup table)。
///
/// Id 為 int 而非 ISO 字串, 理由:
///   - DB 內 FK 為 int 效率較好
///   - ISO 代碼 (TW, US) 存在 IsoCode 欄位查詢即可
///
/// Seed 資料: 見 V3/seed/countries.json (backend 啟動時檢查表為空再匯入,
/// 不走 EF HasData; 詳見 V3 設計討論)。
///
/// ⚠ 寫入政策 (已拍板): Lookup table — 只 INSERT, 不 UPDATE / DELETE。
///   - 新增國家 = 表內多一筆 row, 透過 seed JSON 補列或管理工具加入。
///   - 不修改既有列 (避免影響已綁定此國家的 Account 顯示)。
///   - DbContext 對 Account → Country 設 OnDelete(DeleteBehavior.Restrict) 作為防呆
///     (萬一程式誤刪會擋下), 但實務上不會觸發。
///   - 不加 IsActive 旗標 — 此版本不需要「停用但保留」的能力, 真要停用就不再讓 UI 選即可。
///
///   Fluent API 範例 (寫在 Account 那邊):
///     b.HasOne(a =&gt; a.Country)
///      .WithMany(c =&gt; c.Accounts)
///      .HasForeignKey(a =&gt; a.CountryId)
///      .OnDelete(DeleteBehavior.Restrict);
/// </summary>
public class Country
{
    public int Id { get; set; }

    /// <summary>ISO 3166-1 alpha-2, 例如 "TW", "US"。</summary>
    [MaxLength(2)]
    public string IsoCode { get; set; } = null!;

    /// <summary>國家中文 / 英文名稱, 例如 "Taiwan"。</summary>
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}

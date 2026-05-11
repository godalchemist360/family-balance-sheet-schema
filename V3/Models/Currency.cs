using System.ComponentModel.DataAnnotations;

namespace Yourtime.Financial.Domain.Models;

/// <summary>
/// 幣別對照表 (lookup table)。
///
/// Id 為 int 而非 ISO 字串, 理由同 Country。
///
/// Seed 資料: 見 V3/seed/currencies.json (backend 啟動時檢查表為空再匯入,
/// 不走 EF HasData; 詳見 V3 設計討論)。
///
/// ⚠ 寫入政策 (已拍板): Lookup table — 只 INSERT, 不 UPDATE / DELETE。
///   - 新增幣別 = 表內多一筆 row, 透過 seed JSON 補列或管理工具加入。
///   - 不修改既有列 (避免影響已綁定此幣別的 HistoryEntity 顯示)。
///   - DbContext 對 HistoryEntity → Currency 設 OnDelete(DeleteBehavior.Restrict) 作為防呆
///     (萬一程式誤刪會擋下), 但實務上不會觸發。
///   - 不加 IsActive 旗標 — 此版本不需要「停用但保留」的能力, 真要停用就不再讓 UI 選即可。
///
///   Fluent API 範例 (寫在 HistoryEntity 那邊):
///     b.HasOne(h =&gt; h.Currency)
///      .WithMany(c =&gt; c.HistoryEntries)
///      .HasForeignKey(h =&gt; h.CurrencyId)
///      .OnDelete(DeleteBehavior.Restrict);
/// </summary>
public class Currency
{
    public int Id { get; set; }

    /// <summary>ISO 4217, 例如 "USD", "TWD"。</summary>
    [MaxLength(3)]
    public string Code { get; set; } = null!;

    /// <summary>幣別符號, 例如 "$", "NT$"。</summary>
    [MaxLength(10)]
    public string Symbol { get; set; } = null!;

    /// <summary>小數位數, 例如 USD = 2, JPY = 0。</summary>
    public int DecimalPlaces { get; set; }

    public ICollection<HistoryEntity> HistoryEntries { get; set; } = new List<HistoryEntity>();
}

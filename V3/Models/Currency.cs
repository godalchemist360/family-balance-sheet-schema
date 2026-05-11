using System.ComponentModel.DataAnnotations;

namespace Yourtime.Financial.Domain.Models;

/// <summary>
/// 幣別對照表 (lookup table)。
///
/// Id 為 int 而非 ISO 字串, 理由同 Country。
///
/// Seed 資料: 見 V3/seed/currencies.json (由 backend 啟動時或 migration 帶入)。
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

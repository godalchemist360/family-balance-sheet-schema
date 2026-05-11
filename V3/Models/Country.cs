using System.ComponentModel.DataAnnotations;

namespace Yourtime.Financial.Domain.Models;

/// <summary>
/// 國家對照表 (lookup table)。
///
/// Id 為 int 而非 ISO 字串, 理由:
///   - DB 內 FK 為 int 效率較好
///   - ISO 代碼 (TW, US) 存在 IsoCode 欄位查詢即可
///
/// Seed 資料: 見 V3/seed/countries.json (由 backend 啟動時或 migration 帶入)。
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

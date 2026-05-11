using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Yourtime.Financial.Domain.Models;

/// <summary>
/// 變動屬性 / 事件紀錄 (對應 jsonc 的 history_entries[])。
/// 透過 from/to/base account FK 關聯 Account。
/// </summary>
public class HistoryEntity
{
    /// <summary>ULID, 26 字元 Crockford Base32。</summary>
    [MaxLength(26)]
    public string Id { get; set; } = null!;

    // ----- 所屬 Balance (jsonc 是隱含的, EF 需要明確 FK) -----
    [MaxLength(26)]
    public string BalanceId { get; set; } = null!;
    [ForeignKey(nameof(BalanceId))]
    public Balance Balance { get; set; } = null!;

    // ----- 行為描述 -----
    [MaxLength(200)]
    public string Title { get; set; } = null!;
    public string? Description { get; set; }

    // ----- 性質旗標 -----
    public bool IsOngoing { get; set; }
    public bool Variability { get; set; }
    public bool Sign { get; set; }

    // ----- 時間 -----
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    // ----- 關聯 account (nav nullability 與 FK 一致) -----
    [MaxLength(26)]
    public string? FromAccountId { get; set; }
    [ForeignKey(nameof(FromAccountId))]
    [InverseProperty(nameof(Account.HistoryEntries_FromAccountId))]
    public Account? FromAccount { get; set; } // FK nullable → nav nullable

    [MaxLength(26)]
    public string? ToAccountId { get; set; }
    [ForeignKey(nameof(ToAccountId))]
    [InverseProperty(nameof(Account.HistoryEntries_ToAccountId))]
    public Account? ToAccount { get; set; } // FK nullable → nav nullable

    [MaxLength(26)]
    public string BaseAccountId { get; set; } = null!;
    [ForeignKey(nameof(BaseAccountId))]
    [InverseProperty(nameof(Account.HistoryEntries_BaseAccountId))]
    public Account BaseAccount { get; set; } = null!; // FK non-null → nav non-null

    // ----- 金額 / 數量 (decimal as string, 後端解析為 decimal) -----
    public string Quantity { get; set; } = null!;
    public string Amount { get; set; } = null!;

    public int CurrencyId { get; set; }
    [ForeignKey(nameof(CurrencyId))]
    public Currency Currency { get; set; } = null!; // FK non-null → nav non-null

    // ----- 利率 / 頻率 / 還款 -----
    public string? InterestRate { get; set; } // decimal as string
    public Frequency? Frequency { get; set; }
    public RepaymentMethod? RepaymentMethod { get; set; }
    public int? GracePeriodMonths { get; set; }

    /// <summary>
    /// 排除日 (不觸發事件的特例日期, 如假日)。
    /// ⚠ EF Core 無法直接 map List&lt;DateTime&gt; 至單欄。需在 DbContext 設定 value converter:
    ///   b.Property(h =&gt; h.ExcludedDates)
    ///    .HasConversion(
    ///        v =&gt; v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
    ///        v =&gt; v == null ? null : JsonSerializer.Deserialize&lt;List&lt;DateTime&gt;&gt;(v, (JsonSerializerOptions?)null))
    ///    .HasColumnType("TEXT"); // SQLite 用 TEXT 存 JSON
    /// 並加 ValueComparer 處理變更追蹤 (避免 EF 認為集合永遠沒改):
    ///   .Metadata.SetValueComparer(new ValueComparer&lt;List&lt;DateTime&gt;&gt;(
    ///        (a, b) =&gt; (a == null &amp;&amp; b == null) || (a != null &amp;&amp; b != null &amp;&amp; a.SequenceEqual(b)),
    ///        v =&gt; v == null ? 0 : v.Aggregate(0, (h, d) =&gt; HashCode.Combine(h, d)),
    ///        v =&gt; v == null ? null! : v.ToList()));
    /// </summary>
    public List<DateTime>? ExcludedDates { get; set; }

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
}

/// <summary>
/// 觸發頻率 enum。
///
/// PascalCase ↔ snake_case:
///   Daily        ↔ daily
///   Weekly       ↔ weekly
///   Biweekly     ↔ biweekly
///   Monthly      ↔ monthly
///   Quarterly    ↔ quarterly
///   SemiAnnually ↔ semi_annually
///   Annually     ↔ annually
///
/// ⚠ 序列化由 Program.cs 全域
///   JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) 處理。
///   若 Program.cs 漏設, 會被當成 int 輸出 (0/1...), 完全不符 jsonc 預期;
///   建議在 backend 啟動時用簡單序列化測試驗證設定已套用。
/// </summary>
public enum Frequency
{
    Daily,        // 每天
    Weekly,       // 每周
    Biweekly,     // 每兩周
    Monthly,      // 每月
    Quarterly,    // 每季
    SemiAnnually, // 每半年
    Annually      // 每年
}

/// <summary>
/// 還款方式 enum。
///
/// PascalCase ↔ snake_case:
///   EqualPayment   ↔ equal_payment    (本息均攤)
///   EqualPrincipal ↔ equal_principal  (本金均攤)
///
/// ⚠ 序列化由 Program.cs 全域
///   JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) 處理。
///   若 Program.cs 漏設, 會被當成 int 輸出 (0/1), 完全不符 jsonc 預期;
///   建議在 backend 啟動時用簡單序列化測試驗證設定已套用。
/// </summary>
public enum RepaymentMethod
{
    EqualPayment,   // 本息均攤
    EqualPrincipal  // 本金均攤
}

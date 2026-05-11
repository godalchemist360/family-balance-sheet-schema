using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Yourtime.Financial.Domain.Models.JsonValues;

/// <summary>
/// fund 專屬 metadata。
///
/// EF mapping: 將以 OwnsOne().ToJson() 存成 JSON column。
///   b.OwnsOne(a =&gt; a.FundMetadata, n =&gt; n.ToJson());
/// </summary>
public class FundMetadata
{
    /// <summary>基金代碼 (各國格式不同, 例: ISIN "LU0099574567")。</summary>
    [MaxLength(50)]
    public string Code { get; set; } = null!;

    public RiskLevel RiskLevel { get; set; }
}

/// <summary>
/// 風險等級 RR1 ~ RR5。
///
/// ⚠ 序列化政策例外 (全 schema 唯一例外):
///   全域 JsonStringEnumConverter(SnakeCaseLower) 會把 "RR1" 轉成 "rr1",
///   但 jsonc 與業界慣例都保留大寫。
///
///   故「故意」在此 enum 加 [JsonConverter(...)], 不帶 naming policy,
///   覆蓋全域設定維持 PascalCase 原樣 ("RR1" / "RR2" ...)。
///
///   這是與 #1 的 AccountType / RealEstateStatus / CreditRatingSystem 不同的處理,
///   後三者「故意不加」[JsonConverter] 是為了避免覆蓋全域 snake_case 政策;
///   RiskLevel 反之, 「故意加」是為了覆蓋全域變回大寫。
///   兩個方向相反, 都是有意為之, 不要統一掉。
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<RiskLevel>))]
public enum RiskLevel
{
    RR1,
    RR2,
    RR3,
    RR4,
    RR5
}

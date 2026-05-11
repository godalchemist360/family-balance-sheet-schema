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
/// 序列化政策: 保留大寫 (RR1 ↔ "RR1"), 為 enum 序列化全域政策的唯一例外。
/// 全域 JsonStringEnumConverter(SnakeCaseLower) 會把它轉成 "rr1", 因此需在這枚 enum
/// 個別指定保留原樣的 converter:
///   方法 1 (推薦): 不對此 enum 套用 naming policy
///     [JsonConverter(typeof(JsonStringEnumConverter&lt;RiskLevel&gt;))]  // 不傳 naming policy
///   方法 2: 每個值用 EnumMember 指定
///     [EnumMember(Value = "RR1")] RR1, ...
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

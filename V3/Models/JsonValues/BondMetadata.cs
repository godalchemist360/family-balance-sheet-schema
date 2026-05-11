using System.ComponentModel.DataAnnotations;

namespace Yourtime.Financial.Domain.Models.JsonValues;

/// <summary>
/// bond 專屬 metadata。
///
/// EF mapping: 將以 OwnsOne().ToJson() 存成 JSON column。
///   b.OwnsOne(a =&gt; a.BondMetadata, n =&gt; n.ToJson());
/// </summary>
public class BondMetadata
{
    public CreditRatingSystem CreditRatingSystem { get; set; }

    /// <summary>評等分數 (格式依 system, 例如 sp 的 "AA+")。</summary>
    [MaxLength(10)]
    public string CreditRatingScore { get; set; } = null!;
}

/// <summary>
/// 信用評等機構 enum。
///
/// PascalCase ↔ snake_case (SnakeCaseLower 對 Sp 不會誤切):
///   Sp ↔ sp / Moodys ↔ moodys / Fitch ↔ fitch
///
/// ⚠ 序列化由 Program.cs 全域
///   JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) 處理。
///   故意「不」在此加 [JsonConverter], 避免屬性層級沒帶 naming policy 反而覆蓋全域設定。
/// </summary>
public enum CreditRatingSystem
{
    Sp,
    Moodys,
    Fitch
}

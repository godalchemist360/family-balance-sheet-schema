using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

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
/// PascalCase ↔ snake_case (注意 Sp 對應 "sp"; SnakeCaseLower policy 不會誤切):
///   Sp ↔ sp / Moodys ↔ moodys / Fitch ↔ fitch
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<CreditRatingSystem>))]
public enum CreditRatingSystem
{
    Sp,
    Moodys,
    Fitch
}

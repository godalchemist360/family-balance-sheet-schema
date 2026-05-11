using System.ComponentModel.DataAnnotations;

namespace Yourtime.Financial.Domain.Models.JsonValues;

/// <summary>
/// real_estate 專屬 metadata。
///
/// EF mapping: 將以 OwnsOne().ToJson() 存成 JSON column。
///   b.OwnsOne(a =&gt; a.RealEstateMetadata, n =&gt; n.ToJson());
///
/// 合法 sub_type 配對:
///   - existing_house: status ∈ { active, sold }; 用 built_year; developer 通常為 null
///   - presale:        status ∈ { active, paid_off, converted }; built_year 為 null; 用 developer
/// (status / sub_type 配對驗證在 service 層處理)
/// </summary>
public class RealEstateMetadata
{
    [MaxLength(500)]
    public string Address { get; set; } = null!;

    /// <summary>樓地板面積 (平方公尺, decimal as string)。</summary>
    [MaxLength(20)]
    public string FloorAreaSqm { get; set; } = null!;

    public RealEstateStatus Status { get; set; }

    /// <summary>建成年 (西元整數); presale 為 null。</summary>
    public int? BuiltYear { get; set; }

    [MaxLength(200)]
    public string? Developer { get; set; }
}

/// <summary>
/// 不動產狀態 enum。
///
/// PascalCase ↔ snake_case:
///   Active ↔ active / Sold ↔ sold / PaidOff ↔ paid_off / Converted ↔ converted
///
/// ⚠ 序列化由 Program.cs 全域
///   JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) 處理。
///   故意「不」在此加 [JsonConverter], 避免屬性層級沒帶 naming policy 反而覆蓋全域設定。
/// </summary>
public enum RealEstateStatus
{
    Active,
    Sold,
    PaidOff,
    Converted
}

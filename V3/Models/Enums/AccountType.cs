using System.Text.Json.Serialization;

namespace Yourtime.Financial.Domain.Models.Enums;

/// <summary>
/// 帳戶大類。
///
/// JSON 序列化政策:
///   PascalCase (C#) ↔ snake_case (JSON)
///   RealEstate      ↔ real_estate
///   Insurance       ↔ insurance
///   Bond            ↔ bond
///   Fund            ↔ fund
///   Securities      ↔ securities
///   Loan            ↔ loan
///   DepositAccount  ↔ deposit_account
///
/// 設定方式 (Program.cs / DbContext 全域):
///   builder.Services.ConfigureHttpJsonOptions(o =&gt; {
///       o.SerializerOptions.Converters.Add(
///           new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower));
///   });
///
/// DB 儲存: 建議 HasConversion&lt;string&gt;() 存字串而非 int
/// (報表 / debug 直覺; 改 enum 順序不會壞資料)。
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<AccountType>))]
public enum AccountType
{
    RealEstate,
    Insurance,
    Bond,
    Fund,
    Securities,
    Loan,
    DepositAccount
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Yourtime.Financial.Domain.Models.JsonValues;
using Yourtime.Financial.Domain.Models.Enums;

namespace Yourtime.Financial.Domain.Models;

/// <summary>
/// 一筆資產 / 負債物件 (一棟房 / 一張保單 / 一個券商戶 / 一筆貸款...)。
/// </summary>
public class Account
{
    /// <summary>ULID, 26 字元 Crockford Base32。</summary>
    [MaxLength(26)]
    public string Id { get; set; } = null!;

    // ----- 所屬 Balance (jsonc 是隱含的, EF 需要明確 FK) -----
    [MaxLength(26)]
    public string BalanceId { get; set; } = null!;
    [ForeignKey(nameof(BalanceId))]
    public Balance Balance { get; set; } = null!;

    // ----- 大類 / 子類 -----
    /// <summary>
    /// 大類 enum。JSON 序列化採 snake_case (real_estate / deposit_account ...)。
    /// 在 DbContext 全域加: JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower)
    /// 或在這欄位加 [JsonConverter(typeof(JsonStringEnumConverter&lt;AccountType&gt;))]。
    /// DB 儲存策略待拍板: 存 int (預設) 或 string (HasConversion&lt;string&gt;())?
    /// 建議存 string, 報表 / debug 直覺, 改 enum 順序不會壞資料。
    /// </summary>
    public AccountType Type { get; set; }

    /// <summary>
    /// 子分類字串。設計決策: 不拆成多個 enum, 改用 string + validation。
    /// 理由:
    ///   - 合法值依 Type 而異 (real_estate 的 existing_house 不適用於 loan)
    ///   - C# 沒有依賴型別, 用一個 enum 撐起所有 Type 會散落, 拆 7 個 enum 又破壞欄位統一性
    ///   - 字串 + 在 service 層做 (Type, SubType) 配對驗證最務實
    /// 合法值列表維護在 master-schema.jsonc; backend 在 ValidateSubType(type, sub_type) 檢查。
    /// </summary>
    [MaxLength(50)]
    public string SubType { get; set; } = null!;

    public int CountryId { get; set; }
    [ForeignKey(nameof(CountryId))]
    public Country Country { get; set; } = null!; // FK 為 int (non-null), nav 非 nullable

    [MaxLength(50)]
    public string? YourtimeProductId { get; set; }

    [MaxLength(200)]
    public string Title { get; set; } = null!;
    public string? Description { get; set; }

    /// <summary>
    /// 持有人列表。將以 OwnsMany().ToJson() 存成 JSON column。
    /// Fluent API (DbContext):
    ///   b.OwnsMany(a =&gt; a.Ownership, n =&gt; n.ToJson());
    /// </summary>
    public ICollection<Ownership> Ownership { get; set; } = new List<Ownership>();

    // ----- type 專屬 metadata (擇一; 將以 OwnsOne().ToJson() 存) -----
    // Fluent API: b.OwnsOne(a =&gt; a.RealEstateMetadata, n =&gt; n.ToJson()); (其餘同理)
    public RealEstateMetadata? RealEstateMetadata { get; set; }
    public BondMetadata? BondMetadata { get; set; }
    public FundMetadata? FundMetadata { get; set; }
    public LoanMetadata? LoanMetadata { get; set; }

    // ----- audit (system-managed; jsonc 不含這些欄位) -----
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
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

    // ----- 反向 nav: HistoryEntity 的三個 FK 各自對應一個集合 -----
    // 用 [InverseProperty] 讓 EF 明確知道哪個 collection 對哪個 FK
    [InverseProperty(nameof(HistoryEntity.FromAccount))]
    public ICollection<HistoryEntity> HistoryEntries_FromAccountId { get; set; } = new List<HistoryEntity>();

    [InverseProperty(nameof(HistoryEntity.ToAccount))]
    public ICollection<HistoryEntity> HistoryEntries_ToAccountId { get; set; } = new List<HistoryEntity>();

    [InverseProperty(nameof(HistoryEntity.BaseAccount))]
    public ICollection<HistoryEntity> HistoryEntries_BaseAccountId { get; set; } = new List<HistoryEntity>();

    // ----- 父子關聯 (透過 AccountMapping join entity) -----
    // 此 Account 作為「子」時, 收集所有把它指向 child 的 mapping
    [InverseProperty(nameof(AccountMapping.ChildAccount))]
    public ICollection<AccountMapping> ParentMappings { get; set; } = new List<AccountMapping>();

    // 此 Account 作為「父」時, 收集所有把它指向 parent 的 mapping
    [InverseProperty(nameof(AccountMapping.ParentAccount))]
    public ICollection<AccountMapping> ChildMappings { get; set; } = new List<AccountMapping>();
}

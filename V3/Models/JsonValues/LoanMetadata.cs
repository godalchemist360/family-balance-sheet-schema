using System.ComponentModel.DataAnnotations;

namespace Yourtime.Financial.Domain.Models.JsonValues;

/// <summary>
/// loan 專屬 metadata。
///
/// EF mapping: 將以 OwnsOne().ToJson() 存成 JSON column。
///   b.OwnsOne(a =&gt; a.LoanMetadata, n =&gt; n.ToJson());
/// </summary>
public class LoanMetadata
{
    /// <summary>綁約年限 (年)。</summary>
    public int LockInYears { get; set; }

    /// <summary>違約金金額 (decimal as string; 幣別同 loan 主幣別)。</summary>
    [MaxLength(30)]
    public string EarlyTerminationPenalty { get; set; } = null!;
}

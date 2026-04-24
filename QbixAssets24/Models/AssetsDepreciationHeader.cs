using System;
using System.Collections.Generic;

namespace QbixAssets24.Models;

public partial class AssetsDepreciationHeader
{
    public decimal DepreciationHeaderId { get; set; }

    public DateTime? DepreciationPeriod { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public DateTime? VoucherDate { get; set; }

    public string? VoucherNo { get; set; }

    public string? UserName { get; set; }

    public int? UserId { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public string? Months { get; set; }
}

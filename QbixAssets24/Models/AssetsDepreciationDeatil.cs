using System;
using System.Collections.Generic;

namespace QbixAssets24.Models;

public partial class AssetsDepreciationDeatil
{
    public decimal DepreciationId { get; set; }

    public int? AssetId { get; set; }

    public string? AssetNo { get; set; }

    public string? AssetName { get; set; }

    public decimal? Price { get; set; }

    public decimal? Periods { get; set; }

    public DateTime? DepriciationStartDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public decimal? AccumulatedDepriciation { get; set; }

    public decimal? DepreciationPeriods { get; set; }

    public decimal? Depreciation { get; set; }

    public decimal? Accumulated { get; set; }

    public decimal? NetBookValue { get; set; }

    public string? VoucherNo { get; set; }

    public int? DepreciationHeaderId { get; set; }

    public decimal? OldNetBookValue { get; set; }
}

using System;
using System.Collections.Generic;

namespace QbixAssets24.Models;

public partial class AssetsAssetsGroup
{
    public decimal GroupId { get; set; }

    public string? Code { get; set; }

    public string? GroupName { get; set; }

    public decimal? ParentGroupId { get; set; }

    public bool? IsSubGroup { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public bool? InActive { get; set; }

    public string? Path { get; set; }

    public bool? IsDefault { get; set; }

    public bool? TrackInventory { get; set; }

    public string? UsefullLife { get; set; }

    public string? DepriciationMethod { get; set; }

    public decimal? AccuDepAccountId { get; set; }

    public decimal? SaleAccountId { get; set; }

    public decimal? ExpenseAccountId { get; set; }

    public decimal? CostAccountId { get; set; }
}

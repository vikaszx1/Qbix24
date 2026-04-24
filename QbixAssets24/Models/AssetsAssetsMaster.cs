using System;
using System.Collections.Generic;

namespace QbixAssets24.Models;

public partial class AssetsAssetsMaster
{
    public decimal AssetId { get; set; }

    public string? AssetName { get; set; }

    public string? Description { get; set; }

    public int? SupplierId { get; set; }

    public int? GroupId { get; set; }

    public DateTime? PurchaseDate { get; set; }

    public decimal? Quantity { get; set; }

    public decimal? Price { get; set; }

    public string? DepriciationMethod { get; set; }

    public decimal? DepriciationMonth { get; set; }

    public decimal? AccumulatedDepriciation { get; set; }

    public decimal? NetBookValue { get; set; }

    public string? InvoiceNo { get; set; }

    public int? CompanyId { get; set; }

    public int? UserId { get; set; }

    public DateTime? DepriciationStartDate { get; set; }

    public decimal? Periods { get; set; }

    public DateTime? DepriciationEndDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? AssetNo { get; set; }

    public byte[]? AssetImage { get; set; }

    public string? Location { get; set; }

    public decimal? DepreciationPeriods { get; set; }

    public decimal? Depreciation { get; set; }

    public decimal? Accumulated { get; set; }

    public DateTime? DepreciationPeriodMonth { get; set; }

    public bool? Inactive { get; set; }

    public bool? Sold { get; set; }
}

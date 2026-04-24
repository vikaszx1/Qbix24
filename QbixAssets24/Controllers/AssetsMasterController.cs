using QbixAssets24.Helpers;
using QbixAssets24.Models;

namespace QbixAssets24.Controllers;

public class AssetsMasterController : CrudController<AssetsAssetsMaster>
{
    public AssetsMasterController(Qbix24Context context, EmailHelper emailHelper) : base(context, emailHelper) { }

    protected override decimal GetKey(AssetsAssetsMaster e) => e.AssetId;

    protected override void PrepareForCreate(AssetsAssetsMaster e)
    {
        e.CreatedDate = DateTime.Now;
        e.UpdatedDate = null;
    }

    protected override void ApplyUpdate(AssetsAssetsMaster existing, AssetsAssetsMaster incoming)
    {
        existing.AssetNo = incoming.AssetNo;
        existing.AssetName = incoming.AssetName;
        existing.Description = incoming.Description;
        existing.Location = incoming.Location;
        existing.GroupId = incoming.GroupId;
        existing.SupplierId = incoming.SupplierId;
        existing.CompanyId = incoming.CompanyId;
        existing.UserId = incoming.UserId;
        existing.Price = incoming.Price;
        existing.Quantity = incoming.Quantity;
        existing.InvoiceNo = incoming.InvoiceNo;
        existing.PurchaseDate = incoming.PurchaseDate;
        existing.DepriciationMethod = incoming.DepriciationMethod;
        existing.DepriciationStartDate = incoming.DepriciationStartDate;
        existing.DepriciationEndDate = incoming.DepriciationEndDate;
        existing.Periods = incoming.Periods;
        existing.DepriciationMonth = incoming.DepriciationMonth;
        existing.DepreciationPeriods = incoming.DepreciationPeriods;
        existing.DepreciationPeriodMonth = incoming.DepreciationPeriodMonth;
        existing.Depreciation = incoming.Depreciation;
        existing.Accumulated = incoming.Accumulated;
        existing.AccumulatedDepriciation = incoming.AccumulatedDepriciation;
        existing.NetBookValue = incoming.NetBookValue;
        existing.AssetImage = incoming.AssetImage;
        existing.Inactive = incoming.Inactive;
        existing.Sold = incoming.Sold;
        existing.UpdatedDate = DateTime.Now;
    }
}

using QbixAssets24.Helpers;
using QbixAssets24.Models;

namespace QbixAssets24.Controllers;

public class AssetsGroupController : CrudController<AssetsAssetsGroup>
{
    public AssetsGroupController(Qbix24Context context, EmailHelper emailHelper) : base(context, emailHelper) { }

    protected override decimal GetKey(AssetsAssetsGroup e) => e.GroupId;

    protected override void PrepareForCreate(AssetsAssetsGroup e)
    {
        e.CreatedDate = DateTime.Now;
        e.UpdatedDate = null;
    }

    protected override void ApplyUpdate(AssetsAssetsGroup existing, AssetsAssetsGroup incoming)
    {
        existing.Code = incoming.Code;
        existing.GroupName = incoming.GroupName;
        existing.ParentGroupId = incoming.ParentGroupId;
        existing.IsSubGroup = incoming.IsSubGroup;
        existing.InActive = incoming.InActive;
        existing.IsDefault = incoming.IsDefault;
        existing.TrackInventory = incoming.TrackInventory;
        existing.UsefullLife = incoming.UsefullLife;
        existing.DepriciationMethod = incoming.DepriciationMethod;
        existing.AccuDepAccountId = incoming.AccuDepAccountId;
        existing.SaleAccountId = incoming.SaleAccountId;
        existing.ExpenseAccountId = incoming.ExpenseAccountId;
        existing.CostAccountId = incoming.CostAccountId;
        existing.Path = incoming.Path;
        existing.UpdatedDate = DateTime.Now;
    }

    // --- EMAIL FLAG (testing) ---
    // Set SendEmailOnGetAll to true to send an email when GetAll is called.
    // Set recipient details below. Remove or set to false after testing.
    protected override bool SendEmailOnGetAll => true;
    protected override string GetAllEmailRecipient => "kumarvikas3912@gmail.com"; // recipient — dynamic in real usage
    protected override string GetAllEmailRecipientName => "Vikas";
    protected override string GetAllEntityType => "AssetsGroup";
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QbixAssets24.Helpers;
using QbixAssets24.Models;

namespace QbixAssets24.Controllers;

public class AssetsSaleController : CrudController<AssetsAssetsSale>
{
    private readonly EmailHelper _emailHelper;

    public AssetsSaleController(Qbix24Context context, EmailHelper emailHelper) : base(context, emailHelper)
    {
        _emailHelper = emailHelper;
    }

    protected override decimal GetKey(AssetsAssetsSale e) => e.AssetInvoiceId;

    protected override void PrepareForCreate(AssetsAssetsSale e)
    {
        e.CreatedDate = DateTime.Now;
        e.UpdatedDate = null;
    }

    protected override void ApplyUpdate(AssetsAssetsSale existing, AssetsAssetsSale incoming)
    {
        existing.InvoiceNo = incoming.InvoiceNo;
        existing.InvoiceDate = incoming.InvoiceDate;
        existing.InvoiceDueDate = incoming.InvoiceDueDate;
        existing.InvoiceStatus = incoming.InvoiceStatus;
        existing.CustomerId = incoming.CustomerId;
        existing.ContactId = incoming.ContactId;
        existing.CompanyId = incoming.CompanyId;
        existing.CurrencyId = incoming.CurrencyId;
        existing.ExchangeRate = incoming.ExchangeRate;
        existing.TypeId = incoming.TypeId;
        existing.PaymentTermsId = incoming.PaymentTermsId;
        existing.SalesPersonId = incoming.SalesPersonId;
        existing.DeliveryPlaceId = incoming.DeliveryPlaceId;
        existing.CostCentre = incoming.CostCentre;
        existing.Discount = incoming.Discount;
        existing.Bcdiscount = incoming.Bcdiscount;
        existing.TaxRate = incoming.TaxRate;
        existing.BctaxRate = incoming.BctaxRate;
        existing.InvoiceAmount = incoming.InvoiceAmount;
        existing.BcinvoiceAmount = incoming.BcinvoiceAmount;
        existing.Remarks = incoming.Remarks;
        existing.UpdatedDate = DateTime.Now;
    }

    // PUT: api/AssetsSale/5
    // Overrides base Update to send email when InvoiceStatus changes.
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(decimal id, [FromBody] AssetsAssetsSale model)
    {
        if (id != model.AssetInvoiceId) return BadRequest();

        var entity = await _context.Set<AssetsAssetsSale>().FindAsync(id);
        if (entity == null) return NotFound();

        var previousStatus = entity.InvoiceStatus;
        ApplyUpdate(entity, model);
        await _context.SaveChangesAsync();

        if (previousStatus != model.InvoiceStatus)
        {
            await _emailHelper.SendEmailAsync(
                toEmail: "kumarvikas3912@gmail.com",
                toName: "Customer",
                entityType: "AssetSale",
                entityId: id.ToString(),
                fromStatus: previousStatus ?? "-",
                toStatus: model.InvoiceStatus ?? "-",
                actorName: "System"
            );
        }

        return NoContent();
    }
}

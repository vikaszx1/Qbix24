using System;
using System.Collections.Generic;

namespace QbixAssets24.Models;

public partial class AssetsAssetsSale
{
    public decimal AssetInvoiceId { get; set; }

    public decimal? CustomerId { get; set; }

    public decimal? ContactId { get; set; }

    public string? InvoiceNo { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public decimal? InvoiceAmount { get; set; }

    public decimal? BcinvoiceAmount { get; set; }

    public DateTime? InvoiceDueDate { get; set; }

    public string? InvoiceStatus { get; set; }

    public string? Remarks { get; set; }

    public int? PaymentTermsId { get; set; }

    public decimal? Discount { get; set; }

    public decimal? Bcdiscount { get; set; }

    public int? CurrencyId { get; set; }

    public decimal? ExchangeRate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public decimal? TaxRate { get; set; }

    public decimal? BctaxRate { get; set; }

    public int? TypeId { get; set; }

    public int? DeliveryPlaceId { get; set; }

    public int? CompanyId { get; set; }

    public int? SalesPersonId { get; set; }

    public string? CostCentre { get; set; }
}

using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace QbixAssets24.Models;

public partial class Qbix24Context : DbContext
{
    private readonly TableNameOptions _tableNames;

    public Qbix24Context()
    {
        _tableNames = new TableNameOptions();
    }

    public Qbix24Context(DbContextOptions<Qbix24Context> options, IOptions<TableNameOptions>? tableNames = null)
        : base(options)
    {
        _tableNames = tableNames?.Value ?? new TableNameOptions();
    }

    public virtual DbSet<AssetsAssetsGroup> AssetsAssetsGroups { get; set; }

    public virtual DbSet<AssetsAssetsMaster> AssetsAssetsMasters { get; set; }

    public virtual DbSet<AssetsAssetsSale> AssetsAssetsSales { get; set; }

    public virtual DbSet<AssetsDepreciationDeatil> AssetsDepreciationDeatils { get; set; }

    public virtual DbSet<AssetsDepreciationHeader> AssetsDepreciationHeaders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Connection is configured via Program.cs using appsettings.json
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssetsAssetsGroup>(entity =>
        {
            entity.HasKey(e => e.GroupId).HasName("PK_tbl_AssetGroups");

            entity.ToTable(_tableNames.AssetsAssetsGroup);

            entity.Property(e => e.GroupId)
                .ValueGeneratedOnAdd()
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("GroupID");
            entity.Property(e => e.AccuDepAccountId)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("AccuDepAccountID");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.CostAccountId)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("CostAccountID");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DepriciationMethod).HasMaxLength(150);
            entity.Property(e => e.ExpenseAccountId)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("ExpenseAccountID");
            entity.Property(e => e.GroupName).HasMaxLength(150);
            entity.Property(e => e.ParentGroupId)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("ParentGroupID");
            entity.Property(e => e.Path).HasMaxLength(50);
            entity.Property(e => e.SaleAccountId)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("SaleAccountID");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.UsefullLife).HasMaxLength(50);
        });

        modelBuilder.Entity<AssetsAssetsMaster>(entity =>
        {
            entity.HasKey(e => e.AssetId)
                .HasName("PK_tbl_FixedAsset_1");

            entity.ToTable(_tableNames.AssetsAssetsMaster);

            entity.Property(e => e.AssetId)
                .ValueGeneratedOnAdd()
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("AssetID");
            entity.Property(e => e.Accumulated).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.AccumulatedDepriciation).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.AssetImage).HasColumnType("image");
            entity.Property(e => e.AssetName).HasMaxLength(150);
            entity.Property(e => e.AssetNo).HasMaxLength(50);
            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Depreciation).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.DepreciationPeriodMonth).HasColumnType("datetime");
            entity.Property(e => e.DepreciationPeriods).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.DepriciationEndDate).HasColumnType("datetime");
            entity.Property(e => e.DepriciationMethod).HasMaxLength(50);
            entity.Property(e => e.DepriciationMonth).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.DepriciationStartDate).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.GroupId).HasColumnName("GroupID");
            entity.Property(e => e.InvoiceNo).HasMaxLength(50);
            entity.Property(e => e.Location).HasMaxLength(50);
            entity.Property(e => e.NetBookValue).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Periods).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Price).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.PurchaseDate).HasColumnType("datetime");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");
        });

        modelBuilder.Entity<AssetsAssetsSale>(entity =>
        {
            entity.HasKey(e => e.AssetInvoiceId).HasName("PK_tbl_AssetInvoice");

            entity.ToTable(_tableNames.AssetsAssetsSale);

            entity.Property(e => e.AssetInvoiceId)
                .ValueGeneratedOnAdd()
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("AssetInvoiceID");
            entity.Property(e => e.Bcdiscount)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("BCDiscount");
            entity.Property(e => e.BcinvoiceAmount)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("BCInvoiceAmount");
            entity.Property(e => e.BctaxRate)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("BCTaxRate");
            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.ContactId)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("ContactID");
            entity.Property(e => e.CostCentre).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CurrencyId).HasColumnName("CurrencyID");
            entity.Property(e => e.CustomerId)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("CustomerID");
            entity.Property(e => e.DeliveryPlaceId).HasColumnName("DeliveryPlaceID");
            entity.Property(e => e.Discount).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.InvoiceAmount).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceDueDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo).HasMaxLength(150);
            entity.Property(e => e.InvoiceStatus).HasMaxLength(150);
            entity.Property(e => e.PaymentTermsId).HasColumnName("PaymentTermsID");
            entity.Property(e => e.SalesPersonId).HasColumnName("SalesPersonID");
            entity.Property(e => e.TaxRate).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TypeId).HasColumnName("TypeID");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<AssetsDepreciationDeatil>(entity =>
        {
            entity.HasKey(e => e.DepreciationId).HasName("PK_tbl_DepreciationDetails_1");

            entity.ToTable(_tableNames.AssetsDepreciationDeatils);

            entity.Property(e => e.DepreciationId)
                .ValueGeneratedOnAdd()
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("DepreciationID");
            entity.Property(e => e.Accumulated).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.AccumulatedDepriciation).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.AssetId).HasColumnName("AssetID");
            entity.Property(e => e.AssetName).HasMaxLength(150);
            entity.Property(e => e.AssetNo).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Depreciation).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.DepreciationHeaderId).HasColumnName("DepreciationHeaderID");
            entity.Property(e => e.DepreciationPeriods).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.DepriciationStartDate).HasColumnType("datetime");
            entity.Property(e => e.NetBookValue).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.OldNetBookValue).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Periods).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Price).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.VoucherNo).HasMaxLength(50);
        });

        modelBuilder.Entity<AssetsDepreciationHeader>(entity =>
        {
            entity.HasKey(e => e.DepreciationHeaderId)
                .HasName("PK_tbl_Depreciation_1");

            entity.ToTable(_tableNames.AssetsDepreciationHeader);

            entity.Property(e => e.DepreciationHeaderId)
                .ValueGeneratedOnAdd()
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("DepreciationHeaderID");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DepreciationPeriod).HasColumnType("datetime");
            entity.Property(e => e.Months).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.UserName).HasMaxLength(50);
            entity.Property(e => e.VoucherDate).HasColumnType("datetime");
            entity.Property(e => e.VoucherNo).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

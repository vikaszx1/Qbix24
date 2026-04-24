# QbixAssets24 — Assets Module API Documentation

## Summary

This document covers the **Assets Module** of the Qbix24 ERP system, built as an ASP.NET Core Web API. The module manages the full lifecycle of fixed assets — from creating asset groups and registering individual assets, to recording their sale and running periodic depreciation.

During development, we compared two approaches for converting database records into API responses — **AutoMapper** (a popular library) vs **Manual Mapping** (writing the mapping code ourselves). We measured the time taken by each approach on every API call. The result was clear: **manual mapping was consistently faster than AutoMapper**. Because of this finding, the project uses manual mapping throughout, and every list API response includes a `manualMapperExecutionTimeMs` field so you can see exactly how fast the mapping runs in your environment.

---

## Table of Contents
1. [Overview](#overview)
2. [Technology Stack](#technology-stack)
3. [What We Built](#what-we-built)
4. [Project Structure](#project-structure)
5. [Architecture & Design Patterns](#architecture--design-patterns)
6. [Database Configuration](#database-configuration)
7. [API Endpoints](#api-endpoints)
   - [Assets Group](#1-assets-group)
   - [Assets Master](#2-assets-master)
   - [Assets Sale (Asset Invoice)](#3-assets-sale-asset-invoice)
   - [Depreciation Header](#4-depreciation-header)
   - [Depreciation Details](#5-depreciation-details)
8. [Data Models](#data-models)
9. [DTO Reference](#dto-reference)
10. [Pagination](#pagination)
11. [Transaction Endpoint](#transaction-endpoint)
12. [Configuration Reference](#configuration-reference)

---

## Overview

**Module:** Assets

**Project:** QbixAssets24

This is a RESTful Web API for the **Assets Module** of the Qbix24 ERP system. It provides full CRUD operations for managing fixed assets throughout their lifecycle — from grouping and registration to depreciation tracking and eventual sale.

The module covers:
- Organizing assets into hierarchical groups
- Registering individual fixed assets (Asset Master)
- Recording asset sale invoices
- Running and storing periodic depreciation (Header + Detail lines)

---

## Technology Stack

| Component | Technology |
|---|---|
| Framework | ASP.NET Core Web API (.NET 8) |
| ORM | Entity Framework Core 8 |
| Database | Microsoft SQL Server |
| API Documentation | ASP.NET Core OpenAPI (`/openapi/v1.json`) |
| Mapping | Manual static mapping (`FromEntity()` methods) |

**NuGet Packages:**
- `Microsoft.AspNetCore.OpenApi` 8.0.17
- `Microsoft.EntityFrameworkCore.SqlServer` 8.0.17
- `Microsoft.EntityFrameworkCore.Design` 8.0.17

---

## What We Built

### Controllers

We created **5 controllers**, each responsible for one part of the Assets module. Every controller handles the standard operations — get all records, get one record, create, update, and delete.

| Controller | Route | What It Does |
|---|---|---|
| `AssetsGroupController` | `api/AssetsGroup` | Manages asset groups — think of these as categories or folders for your assets (e.g. "Computers", "Furniture", "Vehicles"). Groups can be nested under a parent group, forming a hierarchy. Each group also stores default depreciation settings that assets in that group will follow. |
| `AssetsMasterController` | `api/AssetsMaster` | The heart of the module — registers every individual fixed asset the company owns. Stores purchase details (price, date, invoice, supplier), depreciation schedule, current book value, and whether the asset has been sold or is inactive. |
| `AssetsSaleController` | `api/AssetsSale` | Records the sale invoice when an asset is sold or disposed of. Supports multiple currencies — stores amounts in both the transaction currency and the base currency (BC fields). |
| `AssetsDepreciationHeaderController` | `api/AssetsDepreciationHeader` | Manages depreciation run vouchers. Each time the company runs a depreciation batch (e.g. monthly), one header record is created with the voucher number, period, and status. Also has a special endpoint to save the header and all its asset lines together in one go. |
| `AssetsDepreciationDetailsController` | `api/AssetsDepreciationDetails` | Stores the individual asset lines within a depreciation run. Each record captures how much one specific asset depreciated in that period — old value, new value, accumulated depreciation, etc. |

---

### DTOs (Data Transfer Objects)

For every entity we created **3 DTOs**. Think of DTOs as controlled windows into your data — they decide exactly what information goes in and what comes out.

| DTO Type | Purpose | Example — what's different from the entity |
|---|---|---|
| **CreateDto** | What the client sends when creating a new record | Does NOT include `CreatedDate`, `CreatedBy`, primary key — the server fills these in automatically |
| **UpdateDto** | What the client sends when editing an existing record | Includes the primary key (so we know which record to update), does NOT include `UpdatedDate` — server sets it automatically |
| **ResponseDto** | What the API sends back to the client | Excludes all internal audit fields (`CreatedBy`, `CreatedDate`, `UpdatedBy`, `UpdatedDate`) and sensitive data like `AssetImage` — clients only see what they need |

**Full list of DTOs created:**

| Entity | CreateDto | UpdateDto | ResponseDto |
|---|---|---|---|
| Assets Group | `AssetsGroupCreateDto` | `AssetsGroupUpdateDto` | `AssetsGroupResponseDto` |
| Assets Master | `AssetsMasterCreateDto` | `AssetsMasterUpdateDto` | `AssetsMasterResponseDto` |
| Assets Sale | `AssetsSaleCreateDto` | `AssetsSaleUpdateDto` | `AssetsSaleResponseDto` |
| Depreciation Header | `AssetsDepreciationHeaderCreateDto` | `AssetsDepreciationHeaderUpdateDto` | `AssetsDepreciationHeaderResponseDto` |
| Depreciation Details | `AssetsDepreciationDetailsCreateDto` | `AssetsDepreciationDetailsUpdateDto` | `AssetsDepreciationDetailsResponseDto` |

---

### Special Endpoint — Create Depreciation with Details

On top of the standard CRUD endpoints, we built one extra endpoint:

**`POST /api/AssetsDepreciationHeader/CreateWithDetails`**

This was built to solve a real business problem — when you run a depreciation batch, you always need to save the header (the voucher) AND all the asset lines together. If saving the header works but one asset line fails, you'd end up with incomplete data in the database.

So this endpoint wraps everything in a **database transaction** — either all of it saves successfully, or none of it does. This keeps your data clean and consistent.

---

### Models (Database Entities)

We have **5 database entity models** that map directly to SQL Server tables:

| Model | DB Table | Description |
|---|---|---|
| `AssetsAssetsGroup` | `Assets_AssetsGroup` | Asset group / category |
| `AssetsAssetsMaster` | `Assets_AssetsMaster` | Individual fixed asset records |
| `AssetsAssetsSale` | `Assets_AssetInvoice` | Asset sale invoices |
| `AssetsDepreciationHeader` | `Assets_DepreciationHeader` | Depreciation run voucher header |
| `AssetsDepreciationDeatil` | `Assets_DepreciationDetails` | Depreciation run asset lines |

The `DbContext` (`Qbix24Context`) connects all these models to the database and is configured through `appsettings.json` — including the table names, so they can be changed without touching the code.

---

## Project Structure

```
QbixAssets24/
├── Controllers/
│   ├── AssetsGroupController.cs              # Asset Group CRUD
│   ├── AssetsMasterController.cs             # Asset Master CRUD
│   ├── AssetsSaleController.cs               # Asset Sale / Invoice CRUD
│   ├── AssetsDepreciationHeaderController.cs # Depreciation Header CRUD + transaction endpoint
│   └── AssetsDepreciationDetailsController.cs# Depreciation Details CRUD
│
├── DTOs/
│   ├── AssetsGroup/
│   │   ├── AssetsGroupCreateDto.cs
│   │   ├── AssetsGroupUpdateDto.cs
│   │   └── AssetsGroupResponseDto.cs
│   ├── AssetsMaster/
│   │   ├── AssetsMasterCreateDto.cs
│   │   ├── AssetsMasterUpdateDto.cs
│   │   └── AssetsMasterResponseDto.cs
│   ├── AssetsSale/
│   │   ├── AssetsSaleCreateDto.cs
│   │   ├── AssetsSaleUpdateDto.cs
│   │   └── AssetsSaleResponseDto.cs
│   ├── AssetsDepreciationHeader/
│   │   ├── AssetsDepreciationHeaderCreateDto.cs
│   │   ├── AssetsDepreciationHeaderUpdateDto.cs
│   │   └── AssetsDepreciationHeaderResponseDto.cs
│   └── AssetsDepreciationDetails/
│       ├── AssetsDepreciationDetailsCreateDto.cs
│       ├── AssetsDepreciationDetailsUpdateDto.cs
│       └── AssetsDepreciationDetailsResponseDto.cs
│
├── Models/
│   ├── AssetsAssetsGroup.cs                  # EF entity
│   ├── AssetsAssetsMaster.cs                 # EF entity
│   ├── AssetsAssetsSale.cs                   # EF entity
│   ├── AssetsDepreciationHeader.cs           # EF entity
│   ├── AssetsDepreciationDeatil.cs           # EF entity (note: typo in DB name retained)
│   ├── Qbix24Context.cs                      # EF DbContext
│   └── TableNameOptions.cs                   # Configurable table name bindings
│
├── appsettings.json                          # Connection string + table names
├── Program.cs                                # App bootstrap and DI setup
└── QbixAssets24.csproj
```

---

## Architecture & Design Patterns

### DTO Pattern
Every entity has three separate DTOs:

| DTO Type | Purpose |
|---|---|
| `CreateDto` | Fields the client sends when creating a record. Server-controlled fields (`CreatedDate`, `CreatedBy`) are excluded. |
| `UpdateDto` | Fields the client sends when updating. Includes the entity's primary key. `UpdatedDate` is set server-side. |
| `ResponseDto` | Fields returned to the client. Audit fields (`CreatedBy`, `CreatedDate`, `UpdatedBy`, `UpdatedDate`) and sensitive fields (e.g. `AssetImage`) are intentionally excluded. |

### Manual Mapping vs AutoMapper — Why We Chose Manual

**What is mapping?**
When the API fetches data from the database, it gets a raw database object (entity). Before sending it to the client, we need to convert it into a cleaner response object (DTO) — removing fields like passwords or internal audit dates that clients should not see. This conversion is called "mapping."

**Two approaches were evaluated:**

| Approach | How it works |
|---|---|
| **AutoMapper** | A third-party library that automatically matches field names between the entity and DTO using reflection. Very convenient, less code to write. |
| **Manual Mapping** | You write the mapping yourself — a simple static method (`FromEntity`) that copies each field explicitly. More code, but you are in full control. |

**What we tested:**
We used `System.Diagnostics.Stopwatch` to precisely measure how long each approach took to convert database records into DTOs on every API call. The result was included in the API response as `manualMapperExecutionTimeMs` so it could be observed in real usage.

**Result: Manual mapping was faster.**

AutoMapper uses reflection under the hood — it inspects object types at runtime to figure out which fields to copy. This adds overhead on every call. Manual mapping has none of that — it just copies fields directly, which is as fast as code can get.

**Decision:**
Because manual mapping was proven to be faster through actual measurement, the project dropped AutoMapper entirely and uses manual `FromEntity()` methods everywhere. This also has a side benefit: the mapping is completely explicit and readable — if you want to know what the API returns, you just read the method.

```csharp
// Example — each ResponseDto has this static method
public static AssetsGroupResponseDto FromEntity(AssetsAssetsGroup entity) => new()
{
    GroupId = entity.GroupId,
    GroupName = entity.GroupName,
    // ...
    // Fields NOT listed here are simply not returned to the client
};
```

**How to see the mapper speed in action:**
Every list endpoint response includes this field:
```json
"manualMapperExecutionTimeMs": 0.08
```
This tells you exactly how many milliseconds the manual mapping took for that page of results. Typical values are well under 1ms even for large pages.

### Paginated Responses
All `GET` (list) endpoints return a wrapper object with pagination metadata. See [Pagination](#pagination).

### Server-Side Audit Fields
- `CreatedDate` is always set to `DateTime.Now` on the server during `POST` — clients cannot supply it.
- `UpdatedDate` is always set to `DateTime.Now` on the server during `PUT` — clients cannot supply it.
- `CreatedBy` / `UpdatedBy` are stored in the DB model but not surfaced in current DTOs (reserved for future auth integration).

### Configurable Table Names
DB table names are not hardcoded in the EF context. They are injected via `IOptions<TableNameOptions>` and read from `appsettings.json`, allowing the same codebase to point at different table names across environments without code changes.

---

## Database Configuration

**Connection String** (`appsettings.json`):
```
Server=192.168.13.2\SQLDEVSRV2022;Database=Qbix24;User Id=sa;Password=...;TrustServerCertificate=True;
```

**Table Mappings:**

| C# DbSet | DB Table Name (from appsettings.json) |
|---|---|
| `AssetsAssetsGroups` | `Assets_AssetsGroup` |
| `AssetsAssetsMasters` | `Assets_AssetsMaster` |
| `AssetsAssetsSales` | `Assets_AssetInvoice` |
| `AssetsDepreciationDeatils` | `Assets_DepreciationDetails` |
| `AssetsDepreciationHeaders` | `Assets_DepreciationHeader` |

> Note: `AssetsAssetsSale` maps to `Assets_AssetInvoice` (not `Assets_AssetsSale`) in `appsettings.json`.

---

## API Endpoints

All controllers follow the route pattern `api/[controller]`.

### 1. Assets Group

**Base route:** `api/AssetsGroup`

Manages hierarchical groupings of assets. Groups can have a parent (`ParentGroupId`) and can be sub-groups. Each group holds default depreciation settings (method, useful life, linked GL accounts).

| Method | Route | Description |
|---|---|---|
| GET | `/api/AssetsGroup?page=1&pageSize=10` | Paginated list of all asset groups |
| GET | `/api/AssetsGroup/{id}` | Single asset group by `GroupId` |
| POST | `/api/AssetsGroup` | Create a new asset group |
| PUT | `/api/AssetsGroup/{id}` | Update an existing asset group |
| DELETE | `/api/AssetsGroup/{id}` | Delete an asset group |

**Key Fields:**

| Field | Type | Notes |
|---|---|---|
| `GroupId` | decimal | Auto-generated primary key |
| `Code` | string (50) | Short group code |
| `GroupName` | string (150) | Descriptive name |
| `ParentGroupId` | decimal? | Self-referencing parent for hierarchy |
| `IsSubGroup` | bool? | Whether this is a sub-group |
| `IsDefault` | bool? | Marks the default group |
| `TrackInventory` | bool? | Whether to track inventory for this group |
| `UsefullLife` | string (50) | Expected useful life |
| `DepriciationMethod` | string (150) | Depreciation method (e.g., SLM, WDV) |
| `AccuDepAccountId` | decimal? | GL account for accumulated depreciation |
| `SaleAccountId` | decimal? | GL account for asset sale |
| `ExpenseAccountId` | decimal? | GL account for depreciation expense |
| `CostAccountId` | decimal? | GL account for asset cost |
| `InActive` | bool? | Soft-disable flag |

**Hidden from response:** `CreatedBy`, `CreatedDate`, `UpdatedBy`, `UpdatedDate`, `Path`

---

### 2. Assets Master

**Base route:** `api/AssetsMaster`

The core asset registry. Each record represents an individual fixed asset. Tracks purchase details, supplier, depreciation schedule, and current book value.

| Method | Route | Description |
|---|---|---|
| GET | `/api/AssetsMaster?page=1&pageSize=10` | Paginated list of all assets |
| GET | `/api/AssetsMaster/{id}` | Single asset by `AssetId` |
| POST | `/api/AssetsMaster` | Register a new asset |
| PUT | `/api/AssetsMaster/{id}` | Update an existing asset |
| DELETE | `/api/AssetsMaster/{id}` | Delete an asset |

**Key Fields:**

| Field | Type | Notes |
|---|---|---|
| `AssetId` | decimal | Auto-generated primary key |
| `AssetNo` | string (50) | Business asset number |
| `AssetName` | string (150) | Asset name |
| `Description` | string (200) | Description |
| `Location` | string (50) | Physical location |
| `GroupId` | int? | Foreign key → Assets_AssetsGroup |
| `SupplierId` | int? | Foreign key → Supplier |
| `CompanyId` | int? | Foreign key → Company |
| `UserId` | int? | Assigned user |
| `Price` | decimal(18,3) | Purchase price |
| `Quantity` | decimal(18,3) | Quantity |
| `InvoiceNo` | string (50) | Purchase invoice number |
| `PurchaseDate` | datetime? | Date of purchase |
| `DepriciationMethod` | string (50) | Depreciation method |
| `DepriciationStartDate` | datetime? | Start date for depreciation |
| `DepriciationEndDate` | datetime? | End date for depreciation |
| `Periods` | decimal(18,0) | Total depreciation periods |
| `DepriciationMonth` | decimal(18,3) | Monthly depreciation amount |
| `DepreciationPeriods` | decimal(18,3) | Periods elapsed |
| `DepreciationPeriodMonth` | datetime? | Last depreciation period month |
| `Depreciation` | decimal(18,3) | Period depreciation |
| `Accumulated` | decimal(18,3) | Accumulated depreciation (current run) |
| `AccumulatedDepriciation` | decimal(18,3) | Total accumulated depreciation |
| `NetBookValue` | decimal(18,3) | Current net book value |
| `Inactive` | bool? | Soft-disable flag |
| `Sold` | bool? | Whether asset has been sold |

**Hidden from response:** `CreatedBy`, `CreatedDate`, `UpdatedBy`, `UpdatedDate`, `AssetImage`

---

### 3. Assets Sale (Asset Invoice)

**Base route:** `api/AssetsSale`

Records the sale invoice when an asset is disposed of. Supports multi-currency with base-currency (BC) equivalents for amounts, discount, and tax.

| Method | Route | Description |
|---|---|---|
| GET | `/api/AssetsSale?page=1&pageSize=10` | Paginated list of all asset sale invoices |
| GET | `/api/AssetsSale/{id}` | Single invoice by `AssetInvoiceId` |
| POST | `/api/AssetsSale` | Create a new asset sale invoice |
| PUT | `/api/AssetsSale/{id}` | Update an existing invoice |
| DELETE | `/api/AssetsSale/{id}` | Delete an invoice |

**Key Fields:**

| Field | Type | Notes |
|---|---|---|
| `AssetInvoiceId` | decimal | Auto-generated primary key |
| `InvoiceNo` | string (150) | Invoice number |
| `InvoiceDate` | datetime? | Invoice date |
| `InvoiceDueDate` | datetime? | Due date |
| `InvoiceStatus` | string (150) | Status (e.g., Draft, Posted) |
| `CustomerId` | decimal? | Foreign key → Customer |
| `ContactId` | decimal? | Foreign key → Contact |
| `CompanyId` | int? | Foreign key → Company |
| `CurrencyId` | int? | Transaction currency |
| `ExchangeRate` | decimal(18,6) | Exchange rate to base currency |
| `TypeId` | int? | Invoice type |
| `PaymentTermsId` | int? | Payment terms |
| `SalesPersonId` | int? | Sales person |
| `DeliveryPlaceId` | int? | Delivery place |
| `CostCentre` | string (50) | Cost centre code |
| `Discount` | decimal(18,3) | Discount in transaction currency |
| `TaxRate` | decimal(18,3) | Tax rate in transaction currency |
| `InvoiceAmount` | decimal(18,3) | Invoice amount in transaction currency |
| `BcinvoiceAmount` | decimal(18,3) | Invoice amount in base currency |
| `Bcdiscount` | decimal(18,3) | Discount in base currency |
| `BctaxRate` | decimal(18,3) | Tax rate in base currency |

**Hidden from response:** `CreatedBy`, `CreatedDate`, `UpdatedBy`, `UpdatedDate`

---

### 4. Depreciation Header

**Base route:** `api/AssetsDepreciationHeader`

Represents a depreciation run (voucher). Each run has one header and multiple detail lines (one per asset). Also exposes a transactional endpoint to save header + details atomically.

| Method | Route | Description |
|---|---|---|
| GET | `/api/AssetsDepreciationHeader?page=1&pageSize=10` | Paginated list of depreciation headers |
| GET | `/api/AssetsDepreciationHeader/{id}` | Single header by `DepreciationHeaderId` |
| POST | `/api/AssetsDepreciationHeader` | Create header only |
| PUT | `/api/AssetsDepreciationHeader/{id}` | Update an existing header |
| DELETE | `/api/AssetsDepreciationHeader/{id}` | Delete a header |
| **POST** | `/api/AssetsDepreciationHeader/CreateWithDetails` | **Create header + detail lines in one atomic transaction** |

**Key Fields:**

| Field | Type | Notes |
|---|---|---|
| `DepreciationHeaderId` | decimal | Auto-generated primary key |
| `VoucherNo` | string (50) | Depreciation voucher number |
| `VoucherDate` | datetime? | Voucher date |
| `DepreciationPeriod` | datetime? | The accounting period for this run |
| `Months` | string (50) | Month description (e.g., "April 2025") |
| `Status` | string (50) | Status (e.g., Draft, Posted) |
| `Remarks` | string (50) | Notes |
| `UserId` | int? | User who ran the depreciation |
| `UserName` | string (50) | User name |

**Hidden from response:** `CreatedBy`, `CreatedDate`, `UpdatedBy`, `UpdatedDate`

---

### 5. Depreciation Details

**Base route:** `api/AssetsDepreciationDetails`

Individual asset depreciation lines linked to a header. Each row captures the depreciation calculation for one asset in one period.

| Method | Route | Description |
|---|---|---|
| GET | `/api/AssetsDepreciationDetails?page=1&pageSize=10` | Paginated list of all detail lines |
| GET | `/api/AssetsDepreciationDetails/{id}` | Single detail by `DepreciationId` |
| POST | `/api/AssetsDepreciationDetails` | Create a single detail line |
| PUT | `/api/AssetsDepreciationDetails/{id}` | Update a detail line |
| DELETE | `/api/AssetsDepreciationDetails/{id}` | Delete a detail line |

**Key Fields:**

| Field | Type | Notes |
|---|---|---|
| `DepreciationId` | decimal | Auto-generated primary key |
| `DepreciationHeaderId` | int? | Foreign key → AssetsDepreciationHeader |
| `AssetId` | int? | Foreign key → AssetsMaster |
| `AssetNo` | string (50) | Asset number (denormalized) |
| `AssetName` | string (150) | Asset name (denormalized) |
| `VoucherNo` | string (50) | Voucher number (from header) |
| `Price` | decimal(18,3) | Original purchase price |
| `Periods` | decimal(18,3) | Total depreciation periods |
| `DepriciationStartDate` | datetime? | Depreciation start date |
| `Depreciation` | decimal(18,3) | This period's depreciation amount |
| `DepreciationPeriods` | decimal(18,3) | Periods elapsed before this run |
| `Accumulated` | decimal(18,3) | Accumulated depreciation this run |
| `AccumulatedDepriciation` | decimal(18,3) | Total accumulated depreciation |
| `OldNetBookValue` | decimal(18,3) | Net book value before this run |
| `NetBookValue` | decimal(18,3) | Net book value after this run |

**Hidden from response:** `CreatedBy`, `CreatedDate`, `UpdatedBy`, `UpdatedDate`

---

## Data Models

### Entity Relationship Summary

```
AssetsAssetsGroup  (1) ──── (N)  AssetsAssetsMaster
                                        │
                                        └── (N)  AssetsDepreciationDeatil
                                                        │
AssetsDepreciationHeader  (1) ──────────── (N)  AssetsDepreciationDeatil

AssetsAssetsMaster  (1) ──── (N)  AssetsAssetsSale  [via asset being sold]
```

- An **Asset Group** can contain many **Assets**.
- An **Asset Master** can have many **Depreciation Detail** lines across multiple depreciation runs.
- A **Depreciation Header** contains many **Depreciation Detail** lines (one per asset per run).
- An **Asset Sale** records the invoice for the disposal of an asset.

---

## DTO Reference

### Hidden Fields Across All DTOs

The following fields are stored in the database but **never exposed to the client** in any response:

| Field | Reason hidden |
|---|---|
| `CreatedBy` | Internal audit — will be tied to auth system |
| `CreatedDate` | Set server-side; clients cannot supply or see it |
| `UpdatedBy` | Internal audit |
| `UpdatedDate` | Set server-side |
| `AssetImage` | Binary blob — excluded from standard responses |
| `Path` (AssetsGroup) | Internal hierarchy path field |

---

## Pagination

All list (`GET`) endpoints accept `page` and `pageSize` query parameters and return a consistent pagination envelope:

**Request:**
```
GET /api/AssetsMaster?page=2&pageSize=25
```

**Response shape:**
```json
{
  "totalRecords": 150,
  "page": 2,
  "pageSize": 25,
  "totalPages": 6,
  "manualMapperExecutionTimeMs": 0.12,
  "data": [ ... ]
}
```

| Field | Description |
|---|---|
| `totalRecords` | Total rows in the table |
| `page` | Current page number (1-based) |
| `pageSize` | Items per page |
| `totalPages` | Ceiling(totalRecords / pageSize) |
| `manualMapperExecutionTimeMs` | Time taken by the manual `FromEntity` mapping |
| `data` | Array of response DTOs |

**Defaults:** `page=1`, `pageSize=10`

---

## Transaction Endpoint

**POST** `/api/AssetsDepreciationHeader/CreateWithDetails`

Creates a depreciation header and all its associated detail lines in a **single database transaction**. If saving any detail line fails, the entire operation is rolled back — the header is not persisted either.

**Request Body:**
```json
{
  "header": {
    "voucherNo": "DEP-2025-001",
    "voucherDate": "2025-04-30T00:00:00",
    "depreciationPeriod": "2025-04-01T00:00:00",
    "months": "April 2025",
    "status": "Draft",
    "remarks": "Monthly run",
    "userId": 1,
    "userName": "admin"
  },
  "details": [
    {
      "assetId": 10,
      "assetNo": "AST-001",
      "assetName": "Office Laptop",
      "voucherNo": "DEP-2025-001",
      "price": 1500.00,
      "periods": 36,
      "depriciationStartDate": "2023-01-01T00:00:00",
      "depreciation": 41.67,
      "depreciationPeriods": 27,
      "accumulated": 41.67,
      "accumulatedDepriciation": 1125.09,
      "oldNetBookValue": 416.58,
      "netBookValue": 374.91
    }
  ]
}
```

**Success Response (201 Created):**
```json
{
  "header": { ... },
  "details": [ ... ]
}
```

**Failure Response (500):**
```json
{
  "message": "Transaction rolled back.",
  "error": "..."
}
```

---

## Configuration Reference

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=Qbix24;..."
  },
  "TableNames": {
    "AssetsAssetsGroup": "Assets_AssetsGroup",
    "AssetsAssetsMaster": "Assets_AssetsMaster",
    "AssetsAssetsSale": "Assets_AssetInvoice",
    "AssetsDepreciationDeatils": "Assets_DepreciationDetails",
    "AssetsDepreciationHeader": "Assets_DepreciationHeader"
  }
}
```

To change which DB table a feature reads from, update the corresponding key under `TableNames` — no code recompile needed.

### OpenAPI

In development mode, the OpenAPI schema is available at:
```
GET /openapi/v1.json
```

Configured via `builder.Services.AddOpenApi()` and `app.MapOpenApi()` in `Program.cs`.

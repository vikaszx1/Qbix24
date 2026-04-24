using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QbixAssets24.DTOs;
using QbixAssets24.Helpers;
using QbixAssets24.Models;

namespace QbixAssets24.Controllers;

public class AssetsDepreciationHeaderController : CrudController<AssetsDepreciationHeader>
{
    private readonly EmailHelper _emailHelper;

    public AssetsDepreciationHeaderController(Qbix24Context context, EmailHelper emailHelper) : base(context, emailHelper)
    {
        _emailHelper = emailHelper;
    }

    protected override decimal GetKey(AssetsDepreciationHeader e) => e.DepreciationHeaderId;

    protected override void PrepareForCreate(AssetsDepreciationHeader e)
    {
        e.CreatedDate = DateTime.Now;
        e.UpdatedDate = null;
    }

    protected override void ApplyUpdate(AssetsDepreciationHeader existing, AssetsDepreciationHeader incoming)
    {
        existing.VoucherNo = incoming.VoucherNo;
        existing.VoucherDate = incoming.VoucherDate;
        existing.DepreciationPeriod = incoming.DepreciationPeriod;
        existing.Months = incoming.Months;
        existing.Status = incoming.Status;
        existing.Remarks = incoming.Remarks;
        existing.UserId = incoming.UserId;
        existing.UserName = incoming.UserName;
        existing.UpdatedDate = DateTime.Now;
    }

    // Overrides base BuildGetByIdResponse to return header + its detail lines together via manual mapper.
    // No [HttpGet] attribute here — the base class owns the route, this just customizes the response.
    protected override async Task<IActionResult> BuildGetByIdResponse(AssetsDepreciationHeader header, decimal id)
    {
        var details = await _context.AssetsDepreciationDeatils
            .Where(d => d.DepreciationHeaderId == (int)id)
            .ToListAsync();

        return Ok(DepreciationHeaderWithDetailsResponseDto.FromEntities(header, details));
    }

    // POST: api/AssetsDepreciationHeader/CreateWithDetails
    // Saves header + detail lines atomically in a transaction, then sends email notification.
    [HttpPost("CreateWithDetails")]
    public async Task<IActionResult> CreateWithDetails([FromBody] DepreciationHeaderWithDetailsDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var header = dto.Header;
            header.CreatedDate = DateTime.Now;
            header.UpdatedDate = null;

            _context.AssetsDepreciationHeaders.Add(header);
            await _context.SaveChangesAsync();

            foreach (var detail in dto.Details)
            {
                detail.DepreciationHeaderId = (int)header.DepreciationHeaderId;
                detail.CreatedDate = DateTime.Now;
                detail.UpdatedDate = null;
            }

            _context.AssetsDepreciationDeatils.AddRange(dto.Details);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            await _emailHelper.SendEmailAsync(
                toEmail: "kumarvikas3912@gmail.com",
                toName: header.UserName ?? "User",
                entityType: "DepreciationHeader",
                entityId: header.DepreciationHeaderId.ToString(),
                fromStatus: "-",
                toStatus: header.Status ?? "Created",
                actorName: header.UserName ?? "System"
            );

            return CreatedAtAction(nameof(GetById), new { id = header.DepreciationHeaderId },
                DepreciationHeaderWithDetailsResponseDto.FromEntities(header, dto.Details));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { Message = "Transaction rolled back.", Error = ex.Message });
        }
    }
}

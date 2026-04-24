using QbixAssets24.Models;

namespace QbixAssets24.DTOs;

// Justified DTO: combines header + details from two tables.
// No single model represents this combined structure.
public class DepreciationHeaderWithDetailsResponseDto
{
    public decimal DepreciationHeaderId { get; set; }
    public DateTime? DepreciationPeriod { get; set; }
    public DateTime? VoucherDate { get; set; }
    public string? VoucherNo { get; set; }
    public string? UserName { get; set; }
    public int? UserId { get; set; }
    public string? Status { get; set; }
    public string? Remarks { get; set; }
    public string? Months { get; set; }
    public List<AssetsDepreciationDeatil> Details { get; set; } = new();

    // Manual mapper — maps header entity + its detail rows into this combined response
    public static DepreciationHeaderWithDetailsResponseDto FromEntities(
        AssetsDepreciationHeader header,
        List<AssetsDepreciationDeatil> details) => new()
    {
        DepreciationHeaderId = header.DepreciationHeaderId,
        DepreciationPeriod = header.DepreciationPeriod,
        VoucherDate = header.VoucherDate,
        VoucherNo = header.VoucherNo,
        UserName = header.UserName,
        UserId = header.UserId,
        Status = header.Status,
        Remarks = header.Remarks,
        Months = header.Months,
        Details = details
    };
}

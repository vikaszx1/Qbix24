using QbixAssets24.Models;

namespace QbixAssets24.DTOs;

// Used only for the CreateWithDetails transaction endpoint,
// which needs header + detail lines in a single request.
// A DTO is justified here because no single model represents this combined structure.
public class DepreciationHeaderWithDetailsDto
{
    public AssetsDepreciationHeader Header { get; set; } = new();
    public List<AssetsDepreciationDeatil> Details { get; set; } = new();
}

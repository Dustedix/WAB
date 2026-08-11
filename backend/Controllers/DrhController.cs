using Microsoft.AspNetCore.Mvc;
using WAB.Backend.Models;

namespace WAB.Backend.Controllers;

[ApiController]
[Route("api/drh")]
public class DrhController : ControllerBase
{
    [HttpGet("summary")]
    public IActionResult GetSummary([FromQuery] string year, [FromQuery] string month)
    {
        var summary = new
        {
            Year = year,
            Month = month,
            TotalRetention = 0,
            TotalUnit = 0,
            TotalService = 0,
            TotalBooked = 0,
            GeneratedAt = DateTime.UtcNow
        };

        return Ok(summary);
    }

    [HttpGet("retention-list")]
    public IActionResult GetRetentionList(
        [FromQuery] string year,
        [FromQuery] string month,
        [FromQuery] string transOption = "0",
        [FromQuery] string inclPDI = "0",
        [FromQuery] string inclCRO = "0",
        [FromQuery] string groupJobType = "ALL",
        [FromQuery] string categoryKM = "ALL")
    {
        var result = new
        {
            Year = year,
            Month = month,
            TransOption = transOption,
            InclPDI = inclPDI,
            InclCRO = inclCRO,
            GroupJobType = groupJobType,
            CategoryKM = categoryKM,
            Items = Array.Empty<object>(),
            TotalCount = 0
        };

        return Ok(result);
    }

    [HttpGet("export")]
    public IActionResult ExportExcel(
        [FromQuery] string year,
        [FromQuery] string month,
        [FromQuery] string transOption = "0")
    {
        return Ok(new
        {
            Message = "Export Excel DRH berhasil disiapkan.",
            Year = year,
            Month = month,
            FileName = $"DRH_{year}_{month}.xlsx",
            GeneratedAt = DateTime.UtcNow
        });
    }
}

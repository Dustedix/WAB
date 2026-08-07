using Microsoft.AspNetCore.Mvc;
using WAB.Backend.Models;

namespace WAB.Backend.Controllers;

/// <summary>
/// Read-only endpoints for the Daily Retention Harian (DRH) reporting dashboard.
/// No mutations allowed — DRH only surfaces data views and reports.
/// </summary>
[ApiController]
[Route("api/drh")]
public class DrhController : ControllerBase
{
    // In a real system this would be injected via IDrhReportService
    // For now, returns structured placeholder data matching the DRH schema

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

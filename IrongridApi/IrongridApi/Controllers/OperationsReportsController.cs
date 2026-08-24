using IrongridApi.DTOs;
using IrongridApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace IrongridApi.Controllers;

[ApiController]
[Route("api/reports")]
public class OperationsReportsController:ControllerBase
{
    private readonly IReportsService _reportsService;
    public OperationsReportsController(IReportsService reportsService)
    {
        _reportsService = reportsService;
    }
    [HttpGet("critical-assets")]
    public async Task<ActionResult<IEnumerable<AssetReportDto>>> GetCriticalReports()
    {
        return Ok(await _reportsService.GetCriticalAssets());
    }
    [HttpGet("unit/{unitId}/assets")]
    public async Task<ActionResult<IEnumerable<UnitAssetDto>>> GetUnitAssets(int unitId)
    {
        var responce = await _reportsService.GetAssetsByUnitId(unitId);
        if (responce == null)
        {
            return NotFound();
        }
        return Ok(responce);
    }
    [HttpGet("summary-by-unit")]
    public async Task<ActionResult<IEnumerable<AssetReportDto>>> GetUnitSummery()
    {
        return Ok(await _reportsService.GetUnitSummery());
    }
}

using IrongridApi.DTOs;
using IrongridApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace IrongridApi.Controllers;

[ApiController]
[Route("api/assets-status")]

public class AssetStatusController:ControllerBase
{
    private readonly IAssetsStatusService _assetsStatusService;
    public AssetStatusController(IAssetsStatusService assetsStatusService)
    {
        _assetsStatusService = assetsStatusService;
    }
    

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AssetStatusDto>>> GetAssetStatus()
    {
        return Ok(await _assetsStatusService.getAssetStatusAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AssetStatusDto>> GetAssetStatusById(int id)
    {

        var result = await _assetsStatusService.getAssetstatusbyIdAsync(id);
        if (result == null)
        {
            return NotFound();
        }   
        return Ok(result);
    }

    [HttpGet("status")]
    public async Task<ActionResult<IEnumerable<AssetStatusDto>>> GetAssetsByStatus(string status)
    {
        return Ok(await _assetsStatusService.getAssetsWithStatusAsync(status));
    }

}


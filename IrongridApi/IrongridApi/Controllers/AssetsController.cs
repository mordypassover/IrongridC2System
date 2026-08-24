using IrongridApi.DTOs;
using IrongridApi.Models;
using IrongridApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace IrongridApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssetsController : ControllerBase
{
    private readonly IAssetsDbService _assetsDbService;

    public AssetsController(IAssetsDbService assetsDbService)
    {
        _assetsDbService = assetsDbService;
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<AssetDto?>> getAssetById(int id)
    {
        var resopnce = await _assetsDbService.FindAssetAsync(id);
        if (resopnce == null)
        {
            return NotFound();
        }
        return Ok(resopnce); 
    }
    [HttpPost("units")]
    public async Task<ActionResult> CreateUnitAsync(UnitDto NewUnit)
    {
        bool created = await _assetsDbService.CreatUnitAsync(NewUnit);
        if (!created)
        {
            return BadRequest();
        }
        return StatusCode(201);
    }
    [HttpPut("{id}")]
    public async Task<ActionResult<AssetDto>> UpdateAsset(int id,[FromBody] AssetDto asset)
    {
        var updated = await _assetsDbService.UpdateAssetAsync(id, asset);

        if (updated == null)
        {
            return BadRequest();
        }
        return Ok(updated);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsset(int id)
    {
        bool isDeleted =await _assetsDbService.DeleteAsset(id);
        if (!isDeleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}

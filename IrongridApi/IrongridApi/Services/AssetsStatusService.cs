using IrongridApi.Data;
using IrongridApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace IrongridApi.Services;

public class AssetsStatusService:IAssetsStatusService
{
    private readonly AppDbContext _dbContext;

    public AssetsStatusService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<List<AssetStatusDto>> getAssetStatusAsync()
    {
        var qery = _dbContext.Assets.Select( a => new AssetStatusDto { 
            Id = a.Id,
            UnitId = a.UnitId,
            AssetSerial = a.AssetSerial,
            AssetType = a.AssetType,
            RawValue = a.LiveStatuses!=null ? a.LiveStatuses.RawValue : null,
            ProcessedStatus = a.LiveStatuses != null ? a.LiveStatuses.ProcessedStatus : null,
            IsVerified = a.LiveStatuses !=null ? a.LiveStatuses.IsVerified : null,
            LastUpdate = a.LiveStatuses !=null ? a.LiveStatuses.LastUpdate : null
        });
        return await qery.ToListAsync();
    }
    public async Task<AssetStatusDto?> getAssetstatusbyIdAsync(int id)
    {
        var asset = await _dbContext.Assets.FindAsync(id);
        if (asset == null)
        {
            return null;
        }
        return new AssetStatusDto
        {
            Id = asset.Id,
            UnitId = asset.UnitId,
            AssetSerial = asset.AssetSerial,
            AssetType = asset.AssetType,
            RawValue = asset.LiveStatuses != null ? asset.LiveStatuses.RawValue : null,
            ProcessedStatus = asset.LiveStatuses != null ? asset.LiveStatuses.ProcessedStatus : null,
            IsVerified = asset.LiveStatuses != null ? asset.LiveStatuses.IsVerified : null,
            LastUpdate = asset.LiveStatuses != null ? asset.LiveStatuses.LastUpdate : null
        };
        
    }

    public async Task<List<AssetStatusDto>> getAssetsWithStatusAsync(string status)
    {
        var qery = _dbContext.Assets.Select(a => new AssetStatusDto
        {
            Id = a.Id,
            UnitId = a.UnitId,
            AssetSerial = a.AssetSerial,
            AssetType = a.AssetType,
            RawValue = a.LiveStatuses != null ? a.LiveStatuses.RawValue : null,
            ProcessedStatus = a.LiveStatuses != null ? a.LiveStatuses.ProcessedStatus : null,
            IsVerified = a.LiveStatuses != null ? a.LiveStatuses.IsVerified : null,
            LastUpdate = a.LiveStatuses != null ? a.LiveStatuses.LastUpdate : null
        }).Where(a => a.ProcessedStatus != null && a.ProcessedStatus == status);
        return await qery.ToListAsync();
    }


}
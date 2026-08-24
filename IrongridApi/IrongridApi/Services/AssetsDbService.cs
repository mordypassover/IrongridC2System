using IrongridApi.Data;
using IrongridApi.Models;
using IrongridApi.DTOs;

namespace IrongridApi.Services;

public class AssetsDbService: IAssetsDbService
{
    private readonly AppDbContext _dbContext;

    public AssetsDbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AssetDto?> FindAssetAsync(int id)
    {
        var asset = await _dbContext.Assets.FindAsync(id);
        if (asset == null)
        {
            return null;
        }
        return new AssetDto
        {
            Id = asset.Id,
            UnitId = asset.UnitId,
            AssetSerial = asset.AssetSerial,
            AssetType = asset.AssetType
        };


    } 
    public async Task<bool> CreatUnitAsync(UnitDto newUnit)
    {
        try
        {
            await _dbContext.Units.AddAsync(new Unit
            {
                UnitName = newUnit.UnitName,
                Sector = newUnit.Sector
            });
            _dbContext.SaveChanges();
        }
        catch (Exception ex)
        {
            return false;
        }
        return true;
    }
    public async Task<AssetDto?> UpdateAssetAsync(int id, AssetDto updateAsset)
    {
        var oldAsset = await _dbContext.Assets.FindAsync(id);
        if (oldAsset == null)
        {
            return null;
        }
        oldAsset.UnitId = updateAsset.UnitId;
        oldAsset.AssetSerial = updateAsset.AssetSerial;
        //asset type isnt changed to avoid conflict with asset tye in child table.
        _dbContext.SaveChanges();
        return await FindAssetAsync(id);
    }
    public async Task<bool> DeleteAsset(int id)
    {
        var asset = await _dbContext.Assets.FindAsync(id);
        if (asset == null)
        {
            return false;
        }
        _dbContext.Assets.Remove(asset);
        _dbContext.SaveChanges();
        return true;
    }
}

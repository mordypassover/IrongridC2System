using IrongridApi.DTOs;
using IrongridApi.Models;

namespace IrongridApi.Services
{
    public interface IAssetsDbService
    {
        Task<AssetDto> FindAssetAsync(int id);
        Task<bool> CreatUnitAsync(UnitDto newUnit);
        Task<AssetDto?> UpdateAssetAsync(int id, AssetDto updateAsset);
        Task<bool> DeleteAsset(int id);
    }
}

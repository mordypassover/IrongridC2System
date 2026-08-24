using IrongridApi.DTOs;

namespace IrongridApi.Services
{
    public interface IAssetsStatusService
    {
        Task<List<AssetStatusDto>> getAssetStatusAsync();
        Task<AssetStatusDto?> getAssetstatusbyIdAsync(int id);
        Task<List<AssetStatusDto>> getAssetsWithStatusAsync(string status);
    }
}

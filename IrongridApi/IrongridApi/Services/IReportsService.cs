using IrongridApi.DTOs;
using System.Threading.Tasks;

namespace IrongridApi.Services
{
    public interface IReportsService
    {
        Task<IEnumerable<AssetReportDto>> GetCriticalAssets();
        Task<IEnumerable<UnitAssetDto>?> GetAssetsByUnitId(int id);
        Task<IEnumerable<UnitSmmeryDto>> GetUnitSummery();
    }
}

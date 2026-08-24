using IrongridApi.Data;
using IrongridApi.DTOs;
using IrongridApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;

namespace IrongridApi.Services;

public class ReprtsService:IReportsService
{
    private readonly AppDbContext _dbContext;

    public ReprtsService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<IEnumerable<AssetReportDto>> GetCriticalAssets()
    {
        var query = _dbContext.Assets.Where(a => a.LiveStatuses != null).Select(a => new AssetReportDto
        {
            Id = a.Id,
            AssetSerial = a.AssetSerial,
            AssetType = a.AssetType,
            UnitName = a.Unit.UnitName,
            Sector = a.Unit.Sector,
            ProcessedStatus = a.LiveStatuses != null ? a.LiveStatuses.ProcessedStatus : null,
            IsVerified = a.LiveStatuses != null ? a.LiveStatuses.IsVerified : null,
            LastUpdate = a.LiveStatuses != null ? a.LiveStatuses.LastUpdate : null
        }).Where(a => a.ProcessedStatus == "Warning" || a.IsVerified == false);
        return await query.ToListAsync();
    }
    public async Task<IEnumerable<UnitAssetDto>?> GetAssetsByUnitId(int id)
    {
        var unit = await _dbContext.Units.FindAsync(id);
        if (unit == null)
        {
            return null;
        }
        var query = _dbContext.Assets.Where(a => a.UnitId == id).Select(a => new UnitAssetDto
        {
            AssetId = a.Id,
            AssetSerial = a.AssetSerial,
            AssetType = a.AssetType,
            ProcessedStatus = a.LiveStatuses != null ? a.LiveStatuses.ProcessedStatus : null,
            IsVerified = a.LiveStatuses != null ? a.LiveStatuses.IsVerified : null,
            LastUpdate = a.LiveStatuses != null ? a.LiveStatuses.LastUpdate : null
        });
        return await query.ToListAsync();
    }
    public async Task<IEnumerable<UnitSmmeryDto>> GetUnitSummery()
    {

        var query = _dbContext.Units.Select(u => new UnitSmmeryDto
        {
            UnitId = u.Id,
            UnitName = u.UnitName,
            Sector = u.Sector,
            TotalAssets = u.Assets.Count(),
            

        });
        return await query.ToListAsync();
    }



}

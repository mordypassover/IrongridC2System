using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IrongridConsumer.Data;
using IrongridConsumer.Enums;
using IrongridConsumer.Models;
using Microsoft.EntityFrameworkCore;

namespace IrongridConsumer.Services;

public class RegisterToDbService
{
    public readonly AppDbContext _dbContext;

    public RegisterToDbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> AddOrUpdateLiveStatusAsync(FieldReport report)
    {

        var checkInDb = await _dbContext.AssetLiveStatuses
           .FirstOrDefaultAsync(s =>
           s.AssetId == report.AssetId);

        if (checkInDb != null)
        {
            _dbContext.AssetLiveStatuses.Remove(checkInDb);

            _dbContext.SaveChanges();

        }

        AssetLiveStatuses liveStatus;

        if (report.AssetType == "UAV")
        {
            liveStatus = ProsesUav(report);
        }
        else if (report.AssetType == "PerimeterSensor")
        {
            liveStatus = ProsesPerimeterSensor(report);
        }
        else
        {
            return false;
        }
        await _dbContext.AssetLiveStatuses.AddAsync(liveStatus);
        _dbContext.SaveChanges();
        return true;
    }

    private AssetLiveStatuses ProsesUav(FieldReport report)
    {
        string processedStatus = "Warning";

        bool isNum = int.TryParse(report.RawValue, out int batery);
        if (isNum && batery >= 20 && batery <= 100)
        {
            processedStatus = "Stable";
        }
        return new AssetLiveStatuses
        {
            AssetId = report.AssetId,
            AssetType = report.AssetType,
            RawValue = report.RawValue,
            ProcessedStatus = processedStatus,
            IsVerified = batery >= 0 && batery <= 100 && isNum,
            LastUpdate = report.Timestamp
        }; 
    }
    private AssetLiveStatuses ProsesPerimeterSensor(FieldReport report)
    {
        string processedStatus = "Warning";
            bool isVerified = false;

        if (Enum.TryParse(report.RawValue, out Good _) )
        {
            processedStatus = "Stable";
            isVerified = true;
        }
        else if (Enum.TryParse(report.RawValue,out Bad _))
        {   
                isVerified = true;
        }


        return new AssetLiveStatuses
        {
            AssetId = report.AssetId,
            AssetType = report.AssetType,
            RawValue = report.RawValue,
            ProcessedStatus = processedStatus,
            IsVerified = isVerified,
        LastUpdate = report.Timestamp
        };
    }
}

using System.ComponentModel.DataAnnotations;

namespace IrongridApi.DTOs;

public class AssetStatusDto
{
    public int Id { get; set; }
    public int UnitId { get; set; }

    public string AssetSerial { get; set; }
    public string AssetType { get; set; }

    public string? RawValue { get; set; }
   
    public string? ProcessedStatus { get; set; }
    public bool? IsVerified { get; set; }
    
    public DateTime? LastUpdate { get; set; }

}


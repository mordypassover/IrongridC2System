namespace IrongridApi.DTOs;

public class UnitAssetDto
{
    public int AssetId { get; set; }

    public string AssetSerial { get; set; }

    public string AssetType { get; set; }

    public string? ProcessedStatus { get; set; }
    public bool? IsVerified { get; set; }

    public DateTime? LastUpdate { get; set; }

}

using System.ComponentModel.DataAnnotations;

namespace IrongridApi.Models;

public class AssetLiveStatuses
{
    [Key]
    public int AssetId { get; set; }
    [RegularExpression("^UAV|PerimeterSensor$")]
    public string AssetType { get; set; }

    [StringLength(100)]
    public string RawValue { get; set; }
    [StringLength(25)]
    public string ProcessedStatus { get; set; }
    public bool IsVerified { get; set; }
    [Required]
    public DateTime LastUpdate { get; set; }

    public Asset Asset { get; set; } = null!;
}

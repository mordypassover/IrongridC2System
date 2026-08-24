using System.ComponentModel.DataAnnotations;

namespace IrongridApi.DTOs
{
    public class AssetDto
    {
        public int Id { get; set; }
        public int UnitId { get; set; }
        
        public string AssetSerial { get; set; }
        [RegularExpression("^UAV|PerimeterSensor|GenericAsset$")]
        public string AssetType { get; set; }
    }
}

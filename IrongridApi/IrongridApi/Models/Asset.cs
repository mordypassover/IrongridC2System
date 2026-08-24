using System.ComponentModel.DataAnnotations;

namespace IrongridApi.Models
{
    public class Asset
    {
        [Key]
        public int Id { get; set; }
        public int UnitId {  get; set; }
        [StringLength(100)]
        public string AssetSerial {  get; set; }
        [RegularExpression("^UAV|PerimeterSensor|GenericAsset$")]
        public string AssetType {  get; set; }

        public Unit Unit { get; set; }
        public AssetLiveStatuses? LiveStatuses { get; set; }
    }
}

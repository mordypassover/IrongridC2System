using System.ComponentModel.DataAnnotations;

namespace IrongridApi.Models
{
    public class Unit
    {
        [Key]
        public int? Id {  get; set; }

        [StringLength(100)]
        public string UnitName {  get; set; }

        [StringLength(100)]
        public string Sector {  get; set; }

        public ICollection<Asset> Assets { get; set; }=new List<Asset>();
    }
}

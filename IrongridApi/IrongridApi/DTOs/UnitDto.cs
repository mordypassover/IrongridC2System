using System.ComponentModel.DataAnnotations;

namespace IrongridApi.DTOs
{
    public class UnitDto
    {
        [StringLength(100)]
        public string UnitName { get; set; }

        [StringLength(100)]
        public string Sector {get; set;}
    }
}

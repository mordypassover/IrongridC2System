using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrongridConsumer.Models
{
    public class AssetLiveStatuses
    {
        [Key]
        public int AssetId { get; set; }
        public string AssetType { get; set; }
        public string RawValue { get; set; }
        public string ProcessedStatus {  get; set; }
        public bool IsVerified { get; set; }
        public DateTime LastUpdate { get; set; }
    }
}

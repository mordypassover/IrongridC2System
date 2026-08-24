namespace IrongridApi.DTOs
{
    public class AssetReportDto
    {
        public int Id { get; set; }
        
        public string AssetSerial { get; set; }
        
        public string AssetType { get; set; }

        public string UnitName { get; set; }
        public string Sector { get; set; }

        public string? ProcessedStatus { get; set; }
        public bool? IsVerified { get; set; }

        public DateTime? LastUpdate { get; set; }

    }
}

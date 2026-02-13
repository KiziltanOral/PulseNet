namespace PulseNet.Domain.Entities
{
    public class Device
    {
        public Guid Id { get; set; }
        public string IPAddress { get; set; } = string.Empty;
        public string MacAddress { get; set; } = string.Empty;
        public string Vendor { get; set; } = "Unknown";
        public DateTime FirstSeenAt { get; set; }
        public DateTime LastSeenAt { get; set; }
        public Guid? LastScanId { get; set; }
        public bool IsNew { get; set; }
    }
}

namespace PulseNet.Application.DTOs
{
    public class DeviceDto
    {
        public Guid Id { get; set; }
        public string IPAddress { get; set; } = string.Empty;
        public string MacAddress { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public DateTime FirstSeenAt { get; set; }
        public DateTime LastSeenAt { get; set; }
        public bool IsNew { get; set; }
    }
}

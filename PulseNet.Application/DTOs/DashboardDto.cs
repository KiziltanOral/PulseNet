namespace PulseNet.Application.DTOs
{
    public class DashboardDto
    {
        public int TotalDevices { get; set; }
        public int LastScanDeviceCount { get; set; }
        public int NewDeviceCount { get; set; }
        public int UnknownVendorCount { get; set; }
        public List<VendorDistributionDto> VendorDistribution { get; set; } = new();
        public List<DailyTrendDto> DailyTrends { get; set; } = new();
    }
}

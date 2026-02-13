using PulseNet.Domain.Enums;

namespace PulseNet.Application.DTOs
{
    public class ScanResultDto
    {
        public Guid Id { get; set; }
        public string Subnet { get; set; } = string.Empty;
        public ScanStatus Status { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public int DeviceCount { get; set; }
        public int NewDeviceCount { get; set; }
    }
}

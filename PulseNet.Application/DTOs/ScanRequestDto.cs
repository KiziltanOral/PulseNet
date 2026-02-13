namespace PulseNet.Application.DTOs
{
    public class ScanRequestDto
    {
        public string Subnet { get; set; } = string.Empty;
        public int Concurrency { get; set; } = 50;
        public int TimeoutMs { get; set; } = 1000;
    }
}

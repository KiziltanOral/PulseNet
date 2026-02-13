using PulseNet.Application.DTOs;

namespace PulseNet.Application.Services.Interface
{
    /// <summary>
    /// Ağ üzerindeki cihazları keşfetmek için ping ve ARP tablosu kullanan servis.
    /// Verilen subnet içindeki aktif cihazları tespit eder ve MAC adreslerini çözümler.
    /// </summary>
    public interface INetworkDiscoveryService
    {
        /// <summary>
        /// Verilen subnet'teki tüm IP'lere paralel ping atar, aktif olanların MAC adreslerini ARP tablosundan alır.
        /// </summary>
        Task<List<DiscoveredDeviceDto>> ScanSubnetAsync(string subnet, int concurrency = 50, int timeoutMs = 1000);
    }
}
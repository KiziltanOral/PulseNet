using PulseNet.Application.DTOs;

namespace PulseNet.Application.Services.Interface
{
    /// <summary>
    /// Scan işlemlerini yöneten orchestrator servis.
    /// Ağ taraması başlatır, bulunan cihazları kaydeder ve scan geçmişini yönetir.
    /// </summary>
    public interface IScanService
    {
        /// <summary>
        /// Verilen subnet'i tarar, bulunan cihazları kaydeder ve scan sonucunu döner.
        /// </summary>
        Task<ScanResultDto> StartScanAsync(ScanRequestDto request);

        /// <summary>
        /// Belirtilen ID'ye ait scan kaydını ve yeni cihaz sayısını döner.
        /// </summary>
        Task<ScanResultDto?> GetScanAsync(Guid scanId);

        /// <summary>
        /// Tüm scan geçmişini en yeniden eskiye sıralı olarak döner.
        /// </summary>
        Task<List<ScanResultDto>> GetAllScansAsync();
    }
}
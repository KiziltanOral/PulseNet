using PulseNet.Application.DTOs;

namespace PulseNet.Application.Services.Interface
{
    /// <summary>
    /// Dashboard için KPI hesaplama, vendor dağılımı ve zaman trendi verilerini üreten servis.
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// Dashboard verilerini döner: toplam cihaz, yeni cihaz, unknown vendor sayıları, vendor dağılımı ve 14 günlük trend.
        /// </summary>
        Task<DashboardDto> GetDashboardAsync();
    }
}
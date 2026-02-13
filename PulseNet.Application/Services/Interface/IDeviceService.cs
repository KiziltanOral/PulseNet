using PulseNet.Application.DTOs;

namespace PulseNet.Application.Services.Interface
{
    /// <summary>
    /// Cihaz verilerini sorgulama, filtreleme ve istatistik hesaplama işlemlerini yürüten servis.
    /// </summary>
    public interface IDeviceService
    {
        /// <summary>
        /// Cihazları arama, vendor ve yeni cihaz filtrelerine göre listeler.
        /// </summary>
        Task<List<DeviceDto>> GetDevicesAsync(string? search, string? vendor, bool? isNew);

        /// <summary>
        /// Veritabanındaki benzersiz vendor listesini alfabetik sıralı döner.
        /// </summary>
        Task<List<string>> GetVendorsAsync();

        /// <summary>
        /// Belirtilen scan'de bulunan yeni cihaz sayısını döner.
        /// </summary>
        Task<int> GetNewDeviceCountByScanIdAsync(Guid scanId);

        /// <summary>
        /// Toplam cihaz sayısını döner.
        /// </summary>
        Task<int> GetTotalDeviceCountAsync();

        /// <summary>
        /// Vendor bilgisi "Unknown" olan cihaz sayısını döner.
        /// </summary>
        Task<int> GetUnknownVendorCountAsync();

        /// <summary>
        /// Vendor'a göre cihaz sayılarını en çoktan aza sıralı, ilk 10 döner.
        /// </summary>
        Task<List<VendorDistributionDto>> GetVendorDistributionAsync();

        /// <summary>
        /// Son 14 günde günlük yeni cihaz sayılarını döner.
        /// </summary>
        Task<List<DailyTrendDto>> GetDailyTrendsAsync();
    }
}
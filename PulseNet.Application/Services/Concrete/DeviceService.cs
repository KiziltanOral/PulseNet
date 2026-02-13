using Microsoft.EntityFrameworkCore;
using PulseNet.Application.DTOs;
using PulseNet.Application.Services.Interface;
using PulseNet.Infrastructure.Context;

namespace PulseNet.Application.Services.Concrete
{
    public class DeviceService : IDeviceService
    {
        private readonly PulseNetDbContext _context;

        public DeviceService(PulseNetDbContext context)
        {
            _context = context;
        }

        public async Task<List<DeviceDto>> GetDevicesAsync(string? search, string? vendor, bool? isNew)
        {
            try
            {
                var query = _context.Devices.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(d => d.IPAddress.Contains(search) || d.MacAddress.Contains(search));
                }

                if (!string.IsNullOrWhiteSpace(vendor))
                {
                    query = query.Where(d => d.Vendor == vendor);
                }

                if (isNew == true)
                {
                    query = query.Where(d => d.IsNew);
                }

                return await query
                    .OrderByDescending(d => d.LastSeenAt)
                    .Select(d => new DeviceDto
                    {
                        Id = d.Id,
                        IPAddress = d.IPAddress,
                        MacAddress = d.MacAddress,
                        Vendor = d.Vendor,
                        FirstSeenAt = d.FirstSeenAt,
                        LastSeenAt = d.LastSeenAt,
                        IsNew = d.IsNew
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Cihaz listesi alınamadı: {ex.Message}");
                return new List<DeviceDto>();
            }
        }

        public async Task<List<string>> GetVendorsAsync()
        {
            try
            {
                return await _context.Devices
                    .Select(d => d.Vendor)
                    .Distinct()
                    .OrderBy(v => v)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Vendor listesi alınamadı: {ex.Message}");
                return new List<string>();
            }
        }

        public async Task<int> GetNewDeviceCountByScanIdAsync(Guid scanId)
        {
            try
            {
                return await _context.Devices.CountAsync(d => d.LastScanId == scanId && d.IsNew);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Yeni cihaz sayısı alınamadı: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> GetTotalDeviceCountAsync()
        {
            try
            {
                return await _context.Devices.CountAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Toplam cihaz sayısı alınamadı: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> GetUnknownVendorCountAsync()
        {
            try
            {
                return await _context.Devices.CountAsync(d => d.Vendor == "Unknown");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unknown vendor sayısı alınamadı: {ex.Message}");
                return 0;
            }
        }

        public async Task<List<VendorDistributionDto>> GetVendorDistributionAsync()
        {
            try
            {
                return await _context.Devices
                    .GroupBy(d => d.Vendor)
                    .Select(g => new VendorDistributionDto
                    {
                        Vendor = g.Key,
                        Count = g.Count()
                    })
                    .OrderByDescending(v => v.Count)
                    .Take(10)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Vendor dağılımı alınamadı: {ex.Message}");
                return new List<VendorDistributionDto>();
            }
        }

        public async Task<List<DailyTrendDto>> GetDailyTrendsAsync()
        {
            try
            {
                var fourteenDaysAgo = DateTime.UtcNow.AddDays(-14);

                return await _context.Devices
                    .Where(d => d.IsNew && d.FirstSeenAt >= fourteenDaysAgo)
                    .GroupBy(d => d.FirstSeenAt.Date)
                    .Select(g => new DailyTrendDto
                    {
                        Date = g.Key,
                        NewDeviceCount = g.Count()
                    })
                    .OrderBy(t => t.Date)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Günlük trend verileri alınamadı: {ex.Message}");
                return new List<DailyTrendDto>();
            }
        }
    }
}
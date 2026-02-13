using Microsoft.EntityFrameworkCore;
using PulseNet.Application.DTOs;
using PulseNet.Application.Services.Interface;
using PulseNet.Domain.Enums;
using PulseNet.Infrastructure.Context;

namespace PulseNet.Application.Services.Concrete
{
    public class DashboardService : IDashboardService
    {
        private readonly PulseNetDbContext _context;
        private readonly IDeviceService _deviceService;

        public DashboardService(PulseNetDbContext context, IDeviceService deviceService)
        {
            _context = context;
            _deviceService = deviceService;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            try
            {
                var lastScan = await _context.Scans
                    .Where(s => s.Status == ScanStatus.Completed)
                    .OrderByDescending(s => s.FinishedAt)
                    .FirstOrDefaultAsync();

                var totalDevices = await _deviceService.GetTotalDeviceCountAsync();
                var lastScanDeviceCount = lastScan?.DeviceCount ?? 0;
                var newDeviceCount = lastScan != null ? await _deviceService.GetNewDeviceCountByScanIdAsync(lastScan.Id) : 0;
                var unknownVendorCount = await _deviceService.GetUnknownVendorCountAsync();
                var vendorDistribution = await _deviceService.GetVendorDistributionAsync();
                var dailyTrends = await _deviceService.GetDailyTrendsAsync();

                return new DashboardDto
                {
                    TotalDevices = totalDevices,
                    LastScanDeviceCount = lastScanDeviceCount,
                    NewDeviceCount = newDeviceCount,
                    UnknownVendorCount = unknownVendorCount,
                    VendorDistribution = vendorDistribution,
                    DailyTrends = dailyTrends
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Dashboard verileri alınamadı: {ex.Message}");
                return new DashboardDto
                {
                    TotalDevices = 0,
                    LastScanDeviceCount = 0,
                    NewDeviceCount = 0,
                    UnknownVendorCount = 0,
                    VendorDistribution = new List<VendorDistributionDto>(),
                    DailyTrends = new List<DailyTrendDto>()
                };
            }
        }
    }
}
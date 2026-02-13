using Microsoft.EntityFrameworkCore;
using PulseNet.Application.DTOs;
using PulseNet.Application.Services.Interface;
using PulseNet.Domain.Entities;
using PulseNet.Domain.Enums;
using PulseNet.Infrastructure.Context;

namespace PulseNet.Application.Services.Concrete
{
    public class ScanService : IScanService
    {
        private readonly PulseNetDbContext _context;
        private readonly INetworkDiscoveryService _discoveryService;
        private readonly IVendorService _vendorService;
        private readonly IDeviceService _deviceService;

        public ScanService(PulseNetDbContext context, INetworkDiscoveryService discoveryService, IVendorService vendorService, IDeviceService deviceService)
        {
            _context = context;
            _discoveryService = discoveryService;
            _vendorService = vendorService;
            _deviceService = deviceService;
        }

        public async Task<ScanResultDto> StartScanAsync(ScanRequestDto request)
        {
            try
            {
                if (!IsValidSubnet(request.Subnet))
                {
                    throw new ArgumentException($"Geçersiz subnet formatı: {request.Subnet}");
                }

                var scan = new Scan
                {
                    Id = Guid.NewGuid(),
                    Subnet = request.Subnet,
                    Status = ScanStatus.Running,
                    StartedAt = DateTime.UtcNow
                };

                _context.Scans.Add(scan);
                await _context.SaveChangesAsync();

                var discoveredDevices = await _discoveryService.ScanSubnetAsync(request.Subnet, request.Concurrency, request.TimeoutMs);
                var newDeviceCount = 0;

                foreach (var discovered in discoveredDevices)
                {
                    var existingDevice = await _context.Devices.FirstOrDefaultAsync(d => d.MacAddress == discovered.MacAddress);

                    if (existingDevice != null)
                    {
                        existingDevice.IPAddress = discovered.IPAddress;
                        existingDevice.LastSeenAt = DateTime.UtcNow;
                        existingDevice.LastScanId = scan.Id;
                        existingDevice.IsNew = false;
                    }
                    else
                    {
                        var vendor = _vendorService.ResolveVendor(discovered.MacAddress);

                        var device = new Device
                        {
                            Id = Guid.NewGuid(),
                            IPAddress = discovered.IPAddress,
                            MacAddress = discovered.MacAddress,
                            Vendor = vendor,
                            FirstSeenAt = DateTime.UtcNow,
                            LastSeenAt = DateTime.UtcNow,
                            LastScanId = scan.Id,
                            IsNew = true
                        };

                        _context.Devices.Add(device);
                        newDeviceCount++;
                    }
                }

                scan.Status = ScanStatus.Completed;
                scan.FinishedAt = DateTime.UtcNow;
                scan.DeviceCount = discoveredDevices.Count;

                await _context.SaveChangesAsync();

                return new ScanResultDto
                {
                    Id = scan.Id,
                    Subnet = scan.Subnet,
                    Status = scan.Status,
                    StartedAt = scan.StartedAt,
                    FinishedAt = scan.FinishedAt,
                    DeviceCount = scan.DeviceCount,
                    NewDeviceCount = newDeviceCount
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Scan sırasında hata oluştu: {ex.Message}");
                throw;
            }
        }

        public async Task<ScanResultDto?> GetScanAsync(Guid scanId)
        {
            try
            {
                var scan = await _context.Scans.FindAsync(scanId);
                if (scan == null)
                    return null;

                var newDeviceCount = await _deviceService.GetNewDeviceCountByScanIdAsync(scanId);

                return new ScanResultDto
                {
                    Id = scan.Id,
                    Subnet = scan.Subnet,
                    Status = scan.Status,
                    StartedAt = scan.StartedAt,
                    FinishedAt = scan.FinishedAt,
                    DeviceCount = scan.DeviceCount,
                    NewDeviceCount = newDeviceCount
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Scan bilgisi alınamadı: {ex.Message}");
                return null;
            }
        }

        public async Task<List<ScanResultDto>> GetAllScansAsync()
        {
            try
            {
                return await _context.Scans
                    .OrderByDescending(s => s.StartedAt)
                    .Select(s => new ScanResultDto
                    {
                        Id = s.Id,
                        Subnet = s.Subnet,
                        Status = s.Status,
                        StartedAt = s.StartedAt,
                        FinishedAt = s.FinishedAt,
                        DeviceCount = s.DeviceCount
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Scan listesi alınamadı: {ex.Message}");
                return new List<ScanResultDto>();
            }
        }

        private bool IsValidSubnet(string subnet)
        {
            if (string.IsNullOrWhiteSpace(subnet))
            {
                return false;
            }

            var parts = subnet.Split('/');
            if (parts.Length != 2)
            {
                return false;
            }

            if (!System.Net.IPAddress.TryParse(parts[0], out _))
            {
                return false;
            }

            if (!int.TryParse(parts[1], out var prefix) || prefix < 1 || prefix > 32)
            {
                return false;
            }

            return true;
        }
    }
}

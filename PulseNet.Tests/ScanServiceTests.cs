using Microsoft.EntityFrameworkCore;
using PulseNet.Application.DTOs;
using PulseNet.Application.Services.Concrete;
using PulseNet.Application.Services.Interface;
using PulseNet.Infrastructure.Context;

namespace PulseNet.Tests;

public class ScanServiceTests
{
    private PulseNetDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<PulseNetDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new PulseNetDbContext(options);
    }

    [Fact]
    public async Task StartScan_NewDevice_IsNewShouldBeTrue()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var vendorService = new VendorService(typeof(VendorService).Assembly);
        var deviceService = new DeviceService(context);
        var mockDiscovery = new FakeNetworkDiscoveryService(new List<DiscoveredDeviceDto>
        {
            new() { IPAddress = "192.168.1.1", MacAddress = "00:1B:D5:AA:BB:CC" }
        });
        var scanService = new ScanService(context, mockDiscovery, vendorService, deviceService);

        // Act
        var result = await scanService.StartScanAsync(new ScanRequestDto { Subnet = "192.168.1.0/24" });

        // Assert
        Assert.Equal(1, result.DeviceCount);
        Assert.Equal(1, result.NewDeviceCount);
        var device = await context.Devices.FirstAsync();
        Assert.True(device.IsNew);
    }

    [Fact]
    public async Task StartScan_ExistingDevice_IsNewShouldBeFalse()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var vendorService = new VendorService(typeof(VendorService).Assembly);
        var deviceService = new DeviceService(context);
        var mockDiscovery = new FakeNetworkDiscoveryService(new List<DiscoveredDeviceDto>
        {
            new() { IPAddress = "192.168.1.1", MacAddress = "00:1B:D5:AA:BB:CC" }
        });
        var scanService = new ScanService(context, mockDiscovery, vendorService, deviceService);

        // İlk scan - cihaz yeni
        await scanService.StartScanAsync(new ScanRequestDto { Subnet = "192.168.1.0/24" });

        // Act - İkinci scan - aynı cihaz tekrar
        var result = await scanService.StartScanAsync(new ScanRequestDto { Subnet = "192.168.1.0/24" });

        // Assert
        Assert.Equal(1, result.DeviceCount);
        Assert.Equal(0, result.NewDeviceCount);
        var device = await context.Devices.FirstAsync();
        Assert.False(device.IsNew);
    }
}

// Gerçek ağ taraması yapmadan test edebilmek için sahte servis
public class FakeNetworkDiscoveryService : INetworkDiscoveryService
{
    private readonly List<DiscoveredDeviceDto> _devices;

    public FakeNetworkDiscoveryService(List<DiscoveredDeviceDto> devices)
    {
        _devices = devices;
    }

    public Task<List<DiscoveredDeviceDto>> ScanSubnetAsync(string subnet, int concurrency = 50, int timeoutMs = 1000)
    {
        return Task.FromResult(_devices);
    }
}
using PulseNet.Application.Services.Concrete;

namespace PulseNet.Tests;

public class VendorServiceTests
{
    private readonly VendorService _vendorService;

    public VendorServiceTests()
    {
        _vendorService = new VendorService(typeof(VendorService).Assembly);
    }

    [Fact]
    public void ResolveVendor_KnownMac_ReturnsVendor()
    {
        // Arrange - Cisco'nun bilinen bir OUI'si
        var mac = "00:1B:D5:AA:BB:CC";

        // Act
        var vendor = _vendorService.ResolveVendor(mac);

        // Assert
        Assert.NotEqual("Unknown", vendor);
        Assert.Equal("Cisco Systems, Inc", vendor);
    }

    [Fact]
    public void ResolveVendor_UnknownMac_ReturnsUnknown()
    {
        // Arrange - Var olmayan bir OUI
        var mac = "FF:FF:FF:AA:BB:CC";

        // Act
        var vendor = _vendorService.ResolveVendor(mac);

        // Assert
        Assert.Equal("Unknown", vendor);
    }

    [Fact]
    public void ResolveVendor_DashFormat_ReturnsVendor()
    {
        // Arrange - Tire formatında MAC
        var mac = "00-1B-D5-AA-BB-CC";

        // Act
        var vendor = _vendorService.ResolveVendor(mac);

        // Assert
        Assert.NotEqual("Unknown", vendor);
    }

    [Fact]
    public void ResolveVendor_EmptyMac_ReturnsUnknown()
    {
        var vendor = _vendorService.ResolveVendor("");
        Assert.Equal("Unknown", vendor);
    }

    [Fact]
    public void ResolveVendor_NullMac_ReturnsUnknown()
    {
        var vendor = _vendorService.ResolveVendor(null!);
        Assert.Equal("Unknown", vendor);
    }
}
using Microsoft.Extensions.DependencyInjection;
using PulseNet.Application.Services.Concrete;
using PulseNet.Application.Services.Interface;

namespace PulseNet.Application.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddSingleton<IVendorService, VendorService>();
            services.AddScoped<IScanService, ScanService>();
            services.AddScoped<INetworkDiscoveryService, NetworkDiscoveryService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IDeviceService, DeviceService>();

            return services;
        }
    }
}

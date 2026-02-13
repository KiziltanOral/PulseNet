using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PulseNet.Infrastructure.Context;

namespace PulseNet.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddDbContext<PulseNetDbContext>(options =>
                options.UseInMemoryDatabase("PulseNetDb"));

            return services;
        }
    }
}

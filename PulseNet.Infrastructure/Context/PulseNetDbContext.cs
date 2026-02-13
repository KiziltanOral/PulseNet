using Microsoft.EntityFrameworkCore;
using PulseNet.Domain.Entities;

namespace PulseNet.Infrastructure.Context
{
    public class PulseNetDbContext : DbContext
    {
        public PulseNetDbContext(DbContextOptions<PulseNetDbContext> options) : base(options)
        {
        }

        public DbSet<Device> Devices => Set<Device>();
        public DbSet<Scan> Scans => Set<Scan>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Device>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.HasIndex(d => d.MacAddress);
                entity.HasIndex(d => d.IPAddress);
            });

            modelBuilder.Entity<Scan>(entity =>
            {
                entity.HasKey(s => s.Id);
            });
        }
    }
}

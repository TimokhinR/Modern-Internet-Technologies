using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EcoMonitor.Core1.Models;

namespace EcoMonitor.Core1.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Region> Regions { get; set; }
    public DbSet<MonitoringStation> MonitoringStations { get; set; }
    public DbSet<Sensor> Sensors { get; set; }
    public DbSet<Indicator> Indicators { get; set; }
    public DbSet<Measurement> Measurements { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Region - MonitoringStation (1:N)
        builder.Entity<Region>()
            .HasMany(r => r.Stations)
            .WithOne(s => s.Region)
            .HasForeignKey(s => s.RegionId);

        // MonitoringStation - Sensor (1:N)
        builder.Entity<MonitoringStation>()
            .HasMany(s => s.Sensors)
            .WithOne(s => s.MonitoringStation)
            .HasForeignKey(s => s.MonitoringStationId);

        // Sensor - Measurement (1:N)
        builder.Entity<Sensor>()
            .HasMany(s => s.Measurements)
            .WithOne(m => m.Sensor)
            .HasForeignKey(m => m.SensorId);

        // Indicator - Measurement (1:N)
        builder.Entity<Indicator>()
            .HasMany(i => i.Measurements)
            .WithOne(m => m.Indicator)
            .HasForeignKey(m => m.IndicatorId);

        // Sensor - Indicator (M:N)
        builder.Entity<Sensor>()
            .HasMany(s => s.Indicators)
            .WithMany(i => i.Sensors)
            .UsingEntity("SensorIndicators");
    }
}
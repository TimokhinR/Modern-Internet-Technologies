using System.Diagnostics.Metrics;

namespace EcoMonitor.Core1.Models;

public class Sensor
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Model { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public DateTime InstallationDate { get; set; }
    public bool IsActive { get; set; }

    public int MonitoringStationId { get; set; }
    public MonitoringStation MonitoringStation { get; set; } = null!;

    public ICollection<Indicator> Indicators { get; set; }
        = new List<Indicator>();

    public ICollection<Measurement> Measurements { get; set; }
        = new List<Measurement>();
}
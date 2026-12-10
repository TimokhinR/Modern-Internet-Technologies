using System.Diagnostics.Metrics;

namespace EcoMonitor.Core1.Models;

public class Indicator
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public string Description { get; set; } = "";
    public double MinValue { get; set; }
    public double MaxValue { get; set; }

    public ICollection<Sensor> Sensors { get; set; }
        = new List<Sensor>();

    public ICollection<Measurement> Measurements { get; set; }
        = new List<Measurement>();
}
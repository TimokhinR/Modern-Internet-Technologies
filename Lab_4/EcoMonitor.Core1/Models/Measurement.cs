namespace EcoMonitor.Core1.Models;

public class Measurement
{
    public int Id { get; set; }
    public double Value { get; set; }
    public DateTime MeasuredAt { get; set; }
    public string Status { get; set; } = "";
    public string Source { get; set; } = "";
    public string Notes { get; set; } = "";

    public int SensorId { get; set; }
    public Sensor Sensor { get; set; } = null!;

    public int IndicatorId { get; set; }
    public Indicator Indicator { get; set; } = null!;
}
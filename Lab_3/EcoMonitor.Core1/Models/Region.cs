namespace EcoMonitor.Core1.Models;

public class Region
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Country { get; set; } = "";
    public double Area { get; set; }
    public int Population { get; set; }
    public string Description { get; set; } = "";

    public ICollection<MonitoringStation> Stations { get; set; }
        = new List<MonitoringStation>();
}
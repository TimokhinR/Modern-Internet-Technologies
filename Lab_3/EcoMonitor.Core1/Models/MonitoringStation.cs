namespace EcoMonitor.Core1.Models;

public class MonitoringStation
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsActive { get; set; }

    public int RegionId { get; set; }
    public Region Region { get; set; } = null!;

    public ICollection<Sensor> Sensors { get; set; }
        = new List<Sensor>();
}
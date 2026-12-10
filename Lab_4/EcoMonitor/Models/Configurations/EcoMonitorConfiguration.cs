namespace EcoMonitor.Models.Configurations;

public class EcoMonitorConfiguration
{
    public string ApplicationName { get; set; } = "";

    public string ApiKey { get; set; } = "";

    public string AllowedHosts { get; set; } = "*";

    public ConnectionStringsSettings ConnectionStrings { get; set; }
        = new();

    public MonitoringSettings MonitoringSettings { get; set; }
        = new();

    public LoggingSettings Logging { get; set; } = new();
}

public class ConnectionStringsSettings
{
    public string DefaultConnection { get; set; } = "";
}

public class MonitoringSettings
{
    public int RefreshInterval { get; set; }
}

public class LoggingSettings
{
    public Dictionary<string, string> LogLevel { get; set; }
        = new();
}
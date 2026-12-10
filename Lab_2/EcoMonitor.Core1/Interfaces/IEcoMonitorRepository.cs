using EcoMonitor.Core1.Models;

namespace EcoMonitor.Core1.Interfaces;

public interface IEcoMonitorRepository : IRepository
{
    Task<ApplicationUser?> FindUserByEmailAsync(string email);
}
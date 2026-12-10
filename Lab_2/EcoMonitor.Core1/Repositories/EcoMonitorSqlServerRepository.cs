using EcoMonitor.Core1.Data;
using EcoMonitor.Core1.Interfaces;
using EcoMonitor.Core1.Models;

namespace EcoMonitor.Core1.Repositories;

public class EcoMonitorSqlServerRepository
    : BaseSqlServerRepository<ApplicationDbContext>,
      IEcoMonitorRepository
{
    public EcoMonitorSqlServerRepository(ApplicationDbContext db)
        : base(db)
    {
    }

    public async Task<ApplicationUser?> FindUserByEmailAsync(string email)
    {
        return await FirstOrDefaultAsync<ApplicationUser>(
            user => user.Email == email);
    }
}
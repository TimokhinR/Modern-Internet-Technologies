using Microsoft.AspNetCore.Identity;

namespace EcoMonitor.Core1.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
    }
}
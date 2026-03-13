using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebAPIGG3.Models
{
    public class StepsContext:IdentityDbContext<ApplicationUser>
    {
        public DbSet<Department>   Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

        public StepsContext(DbContextOptions<StepsContext> options):base(options)
        {            
        }
    }
}

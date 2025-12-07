using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SampleWebAppWithDB.Entities;

namespace SampleWebAppWithDB.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>

    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Student> Students {get ; set;}
        public DbSet<Department> Departments { get; set; }
    }
}

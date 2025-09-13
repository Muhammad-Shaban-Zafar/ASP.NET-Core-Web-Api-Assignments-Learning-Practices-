using ASP.NETCoreWebApiCrudWithSwagger.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ASP.NETCoreWebApiCrudWithSwagger.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

    }
}

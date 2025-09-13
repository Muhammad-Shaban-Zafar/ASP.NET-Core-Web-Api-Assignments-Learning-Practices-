using Microsoft.EntityFrameworkCore;
using MyWebApi.Domain;

namespace MyWebApi.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

    }
}

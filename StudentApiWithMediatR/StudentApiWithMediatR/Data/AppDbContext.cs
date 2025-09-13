using Microsoft.EntityFrameworkCore;
using StudentApiWithMediatR.Models;

namespace StudentApiWithMediatR.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Student> Students { get; set; }
    }
}
    
using Microsoft.EntityFrameworkCore;
using studentapi.models;

namespace studentapi.data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Student> Students { get; set; }
    }
}
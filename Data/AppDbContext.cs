using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using school.Models;

namespace school.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
               public DbSet<Student> Students { get; set; }

        public DbSet<Teacher> Teachers { get; set; }

        public DbSet<Incident> Incidents { get; set; }
    }
}
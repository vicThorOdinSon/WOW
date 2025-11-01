using Microsoft.EntityFrameworkCore;
using WOW.Models;

namespace WOW.Data
{
    public class WowDbContext : DbContext
    {
        public WowDbContext(DbContextOptions<WowDbContext> options)
            : base(options)
        {
        }

        public DbSet<Heroe> Heroes { get; set; }
        public DbSet<Maestro> Maestros { get; set; }
        public DbSet<Mision> Misiones { get; set; }
    }
}

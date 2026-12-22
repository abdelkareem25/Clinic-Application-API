using Microsoft.EntityFrameworkCore;

namespace ClinicApplication.Contexts
{
    public class ClincDbContext : DbContext
    {
        public ClincDbContext(DbContextOptions<ClincDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
    }
}
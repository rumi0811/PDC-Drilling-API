using Microsoft.EntityFrameworkCore;
using PDCDrillingAPI.Models;

namespace PDCDrillingAPI.Data
{
    public class PDCDbContext : DbContext
    {
        public PDCDbContext(DbContextOptions<PDCDbContext> options) : base(options)
        {
        }

        public DbSet<Rig> Rigs { get; set; }
        public DbSet<Well> Wells { get; set; }
        public DbSet<Crew> Crews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Well>()
                .HasOne(w => w.Rig)
                .WithMany(r => r.Wells)
                .HasForeignKey(w => w.RigId);

            modelBuilder.Entity<Crew>()
                .HasOne(c => c.AssignedWell)
                .WithMany(w => w.Crews)
                .HasForeignKey(c => c.AssignedWellId);
        }
    }
}
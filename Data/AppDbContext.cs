using Microsoft.EntityFrameworkCore;
using TurnuvaYonetimi.Models;

namespace TurnuvaYonetimi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Takim> Takimlar { get; set; }
        public DbSet<Oyuncu> Oyuncular { get; set; }
        public DbSet<Mac> Maclar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Mac>()
                .HasOne(m => m.EvSahibiTakim)
                .WithMany(t => t.EvSahibiMaclar)
                .HasForeignKey(m => m.EvSahibiTakimId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mac>()
                .HasOne(m => m.DeplasmanTakim)
                .WithMany(t => t.DeplasmanMaclar)
                .HasForeignKey(m => m.DeplasmanTakimId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

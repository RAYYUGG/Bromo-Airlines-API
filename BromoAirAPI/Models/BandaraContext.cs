using Microsoft.EntityFrameworkCore;

namespace BromoAirAPI.Models
{
    public class BandaraContext : DbContext
    {
        public BandaraContext(DbContextOptions<BandaraContext> options) : base(options)
        {

        }

        public DbSet<JadwalPenerbangan> JadwalPenerbangan { get; set; } 
        public DbSet<Bandara> Bandara { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JadwalPenerbangan>()
             .HasOne(j => j.BandaraKebarangkatan)
             .WithMany(b => b.jadwalPenerbangan)
             .HasForeignKey(j => j.BandaraKeberangkatanID)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

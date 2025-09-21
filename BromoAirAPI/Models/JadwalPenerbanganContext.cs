using Microsoft.EntityFrameworkCore;

namespace BromoAirAPI.Models
{
    public class JadwalPenerbanganContext : DbContext
    {
        public JadwalPenerbanganContext(DbContextOptions<JadwalPenerbanganContext> options) : base(options) { }

        public DbSet<Bandara> Bandara { get; set; }
        public DbSet<JadwalPenerbangan> JadwalPenerbangan { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JadwalPenerbangan>()
                      .HasOne(j => j.BandaraKebarangkatan)
                      .WithMany()
                      .HasForeignKey(j => j.BandaraKeberangkatanID).OnDelete(DeleteBehavior.Restrict);

        }
    }
}

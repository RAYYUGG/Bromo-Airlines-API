using Microsoft.EntityFrameworkCore;

namespace BromoAirAPI.Models
{
    public class TransaksiHeaderContext : DbContext
    {
        public TransaksiHeaderContext(DbContextOptions<TransaksiHeaderContext> options) : base(options) { }

        public DbSet<TransaksiHeader> TransaksiHeader { get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TransaksiHeader>().HasKey(f => f.ID);
        }
    }
}

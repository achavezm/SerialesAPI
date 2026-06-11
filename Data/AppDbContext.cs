using Microsoft.EntityFrameworkCore;
using SerialesAPI.DTO;

namespace SerialesAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<SerialRecibido> SerialesRecibidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SerialRecibido>()
                .HasIndex(x => new { x.TransactionId, x.Serie })
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}

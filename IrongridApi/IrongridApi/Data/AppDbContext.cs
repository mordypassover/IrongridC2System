using IrongridApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace IrongridApi.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options)
        {
        }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetLiveStatuses> AssetLiveStatuses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Unit>()
                .HasMany(e => e.Assets)
                .WithOne(e => e.Unit)
                .HasForeignKey(e => e.UnitId)
                .IsRequired();

            modelBuilder.Entity<Asset>()
                .HasOne(e => e.LiveStatuses)
                .WithOne(e => e.Asset)
                .HasForeignKey<AssetLiveStatuses>(e => e.AssetId)
                .IsRequired().OnDelete(DeleteBehavior.Cascade);
        }

    }

}

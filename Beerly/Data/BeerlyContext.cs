using Microsoft.EntityFrameworkCore;
using Beerly.Models;

namespace Beerly.Data
{
    public class BeerlyContext : DbContext
    {
        public BeerlyContext(DbContextOptions<BeerlyContext> options) : base(options) { }

        public DbSet<Beer> Beers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Brewery> Breweries { get; set; }
        public DbSet<BeerStyle> BeerStyles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Beer)
                .WithMany()
                .HasForeignKey(r => r.BeerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasIndex(r => new { r.UserId, r.BeerId })
                .IsUnique();

            modelBuilder.Entity<Brewery>(brewery =>
            {
                brewery.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);

                
                brewery.HasIndex(b => new { b.NormalizedName, b.Country }).IsUnique();
                brewery.HasIndex(b => b.Country);

                brewery.HasOne<User>().WithMany()
                    .HasForeignKey(b => b.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BeerStyle>(style =>
            {
                style.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);
                style.HasIndex(s => s.NormalizedName).IsUnique();

                style.HasOne<User>().WithMany()
                    .HasForeignKey(s => s.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Beer>(beer =>
            {
                beer.HasOne<Brewery>().WithMany()
                    .HasForeignKey(b => b.BreweryId)
                    .OnDelete(DeleteBehavior.Restrict);

                beer.HasOne<BeerStyle>().WithMany()
                    .HasForeignKey(b => b.StyleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
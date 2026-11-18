using LoveMemory.Models;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Place> Places => Set<Place>();
    public DbSet<Photo> Photos => Set<Photo>();
    public DbSet<Song> Songs => Set<Song>();
    public DbSet<Letter> Letters => Set<Letter>();
    public DbSet<SpecialDate> SpecialDates => Set<SpecialDate>();
    public DbSet<Settings> Settings => Set<Settings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Place>()
            .HasMany(p => p.Photos)
            .WithOne(ph => ph.Place)
            .HasForeignKey(ph => ph.PlaceId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SpecialDate>()
            .HasMany(sd => sd.Letters)
            .WithOne(l => l.SpecialDate)
            .HasForeignKey(l => l.SpecialDateId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

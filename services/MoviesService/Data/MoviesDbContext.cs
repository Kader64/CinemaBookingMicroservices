using Microsoft.EntityFrameworkCore;
using MoviesService.Models;

namespace MoviesService.Data;

public class MoviesDbContext(DbContextOptions<MoviesDbContext> options) : DbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Auditorium> Auditoriums => Set<Auditorium>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Screening> Screenings => Set<Screening>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seat -> Auditorium
        modelBuilder.Entity<Seat>()
            .HasOne(s => s.Auditorium)
            .WithMany(a => a.Seats)
            .HasForeignKey(s => s.AuditoriumId);

        // Show -> Movie
        modelBuilder.Entity<Screening>()
            .HasOne(s => s.Movie)
            .WithMany(m => m.Screenings)
            .HasForeignKey(s => s.MovieId);

        // Show -> Auditorium
        modelBuilder.Entity<Screening>()
            .HasOne(s => s.Auditorium)
            .WithMany(a => a.Shows)
            .HasForeignKey(s => s.AuditoriumId);

        // A given seat can exist only once per auditorium.
        modelBuilder.Entity<Seat>()
            .HasIndex(s => new { s.AuditoriumId, s.Row, s.Number })
            .IsUnique();
    }
}

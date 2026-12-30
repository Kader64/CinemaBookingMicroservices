using Microsoft.EntityFrameworkCore;
using MoviesService.Models;

namespace MoviesService.Data;

public static class MoviesDbSeeder
{
    public static async Task SeedAsync(MoviesDbContext db)
    {
        if (!await db.Auditoriums.AnyAsync())
        {
            var auditoriums = new List<Auditorium>
            {
                new() { Name = "Room 1", Rows = 8, Columns = 10 },
                new() { Name = "Room 2", Rows = 8, Columns = 10 },
                new() { Name = "Room 3", Rows = 8, Columns = 10 }
            };

            foreach (var room in auditoriums)
            {
                for (var r = 0; r < room.Rows; r++)
                {
                    var rowLetter = ((char)('A' + r)).ToString();
                    for (var n = 1; n <= room.Columns; n++)
                    {
                        room.Seats.Add(new Seat { Row = rowLetter, Number = n });
                    }
                }
            }

            db.Auditoriums.AddRange(auditoriums);
            await db.SaveChangesAsync();
        }

        if (!await db.Movies.AnyAsync())
        {
            var movies = new List<Movie>
            {
                new() { Title = "Inception", Description = "A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.", Genre = "Sci-Fi", DurationMinutes = 148, ReleaseYear = 2010 },
                new() { Title = "Interstellar", Description = "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.", Genre = "Sci-Fi", DurationMinutes = 169, ReleaseYear = 2014 },
                new() { Title = "The Matrix", Description = "A computer hacker learns about the true nature of reality and his role in the war against its controllers.", Genre = "Action", DurationMinutes = 136, ReleaseYear = 1999 },
                new() { Title = "Oppenheimer", Description = "The story of American scientist J. Robert Oppenheimer and his role in the development of the atomic bomb.", Genre = "Drama", DurationMinutes = 180, ReleaseYear = 2023 },
                new() { Title = "Dune: Part Two", Description = "Paul Atreides unites with the Fremen while on a war path against the conspirators who destroyed his family.", Genre = "Sci-Fi", DurationMinutes = 166, ReleaseYear = 2024 },
            };

            db.Movies.AddRange(movies);
            await db.SaveChangesAsync();
        }

        if (!await db.Screenings.AnyAsync())
        {
            var rooms = await db.Auditoriums.OrderBy(a => a.Id).ToListAsync();
            var movies = await db.Movies.OrderBy(m => m.Id).ToListAsync();
            var today = DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc);

            var screenings = new List<Screening>
            {
                new() { MovieId = movies[0].Id, AuditoriumId = rooms[0].Id, StartTime = today.AddDays(0).AddHours(18), BasePrice = 35m },
                new() { MovieId = movies[0].Id, AuditoriumId = rooms[1].Id, StartTime = today.AddDays(0).AddHours(21), BasePrice = 35m },
                new() { MovieId = movies[1].Id, AuditoriumId = rooms[0].Id, StartTime = today.AddDays(1).AddHours(17), BasePrice = 40m },
                new() { MovieId = movies[1].Id, AuditoriumId = rooms[2].Id, StartTime = today.AddDays(1).AddHours(20.5), BasePrice = 40m },
                new() { MovieId = movies[2].Id, AuditoriumId = rooms[1].Id, StartTime = today.AddDays(2).AddHours(19), BasePrice = 30m },
                new() { MovieId = movies[2].Id, AuditoriumId = rooms[0].Id, StartTime = today.AddDays(2).AddHours(22), BasePrice = 30m },
                new() { MovieId = movies[3].Id, AuditoriumId = rooms[2].Id, StartTime = today.AddDays(3).AddHours(18.5), BasePrice = 45m },
                new() { MovieId = movies[3].Id, AuditoriumId = rooms[1].Id, StartTime = today.AddDays(3).AddHours(21.5), BasePrice = 45m },
                new() { MovieId = movies[4].Id, AuditoriumId = rooms[0].Id, StartTime = today.AddDays(4).AddHours(17.5), BasePrice = 42m },
                new() { MovieId = movies[4].Id, AuditoriumId = rooms[2].Id, StartTime = today.AddDays(4).AddHours(20), BasePrice = 42m },
            };

            db.Screenings.AddRange(screenings);
            await db.SaveChangesAsync();
        }
    }
}
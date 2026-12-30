namespace MoviesService.Models;

public class Screening
{
    public int Id { get; set; }

    public int MovieId { get; set; }
    public int AuditoriumId { get; set; }

    public DateTime StartTime { get; set; }
    public decimal BasePrice { get; set; }

    public Movie Movie { get; set; } = null!;
    public Auditorium Auditorium { get; set; } = null!;
}
namespace MoviesService.Models;

public class Auditorium
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Rows { get; set; }
    public int Columns { get; set; }

    public List<Seat> Seats { get; set; } = [];
    public List<Screening> Shows { get; set; } = [];
}

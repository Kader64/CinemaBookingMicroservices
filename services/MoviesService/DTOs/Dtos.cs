namespace MoviesService.DTOs;

public record MovieDto(
    int Id,
    string Title,
    string Description,
    string Genre,
    int DurationMinutes,
    int ReleaseYear,
    string? PosterUrl);

public record AuditoriumDto(
    int Id,
    string Name,
    int Rows,
    int Columns);

public record SeatDto(
    int Id,
    string Row,
    int Number,
    string Label,
    bool IsAvailable);

public record ScreeningDto(
    int Id,
    int MovieId,
    string MovieTitle,
    int AuditoriumId,
    string AuditoriumName,
    DateTime StartTime,
    DateTime EndTime,
    decimal BasePrice,
    int TotalSeats);
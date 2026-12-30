using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesService.Data;
using MoviesService.DTOs;

namespace MoviesService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly MoviesDbContext _db;

    public MoviesController(MoviesDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<MovieDto>>> GetMovies(CancellationToken ct)
    {
        return await _db.Movies
            .AsNoTracking()
            .OrderBy(m => m.Title)
            .Select(m => new MovieDto(m.Id, m.Title, m.Description, m.Genre,
                                      m.DurationMinutes, m.ReleaseYear, m.PosterUrl))
            .ToListAsync(ct);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id, CancellationToken ct)
    {
        var movie = await _db.Movies
            .Where(m => m.Id == id)
            .Select(m => new MovieDto(m.Id, m.Title, m.Description, m.Genre,
                                      m.DurationMinutes, m.ReleaseYear, m.PosterUrl))
            .FirstOrDefaultAsync(ct);

        if(movie is null) return NotFound();
        return movie;
    }
}
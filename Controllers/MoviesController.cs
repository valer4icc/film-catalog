using FilmCatalogApi.Models;
using FilmCatalogApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using FilmCatalogApi.DTOs;

namespace FilmCatalogApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            IEnumerable<Movie> movies = await _movieService.GetAllAsync();

            IEnumerable<MovieDto> result = movies.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Rating = m.Rating,
                Genre = m.Genre != null ? m.Genre.Name : string.Empty,
                Director = m.Director != null ? m.Director.FullName : string.Empty
            });

            return Ok(result);
        }
       
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            Movie? movie = await _movieService.GetByIdAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            MovieDto result = new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Rating = movie.Rating,
                Genre = movie.Genre != null ? movie.Genre.Name : string.Empty,
                Director = movie.Director != null ? movie.Director.FullName : string.Empty
            };

            return Ok(result);
        }

        [HttpGet("by-genre/{genreName}")]
        public async Task<IActionResult> GetByGenre(string genreName)
        {
            IEnumerable<Movie> movies = await _movieService.GetByGenreAsync(genreName);
            return Ok(movies);
        }

        [HttpGet("top/{count}")]
        public async Task<IActionResult> GetTop(int count)
        {
            IEnumerable<Movie> movies = await _movieService.GetTopAsync(count);
            return Ok(movies);
        }

        [HttpGet("year/{year}")]
        public async Task<IActionResult> GetByYear(int year)
        {
            IEnumerable<Movie> movies = await _movieService.GetByYearAsync(year);
            return Ok(movies);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Movie movie)
        {
            Movie createdMovie = await _movieService.CreateAsync(movie);
            return CreatedAtAction(nameof(GetById), new { id = createdMovie.Id }, createdMovie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Movie movie)
        {
            Movie? updatedMovie = await _movieService.UpdateAsync(id, movie);

            if (updatedMovie == null)
            {
                return NotFound();
            }

            return Ok(updatedMovie);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _movieService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
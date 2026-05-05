using FilmCatalogApi.Data;
using FilmCatalogApi.Models;
using FilmCatalogApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FilmCatalogApi.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDbContext _context;

        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Director)
                .ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Director)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Movie>> GetByGenreAsync(string genreName)
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Director)
                .Where(m => m.Genre != null && m.Genre.Name.ToLower() == genreName.ToLower())
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetTopAsync(int count)
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Director)
                .OrderByDescending(m => m.Rating)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetByYearAsync(int year)
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Director)
                .Where(m => m.Year == year)
                .ToListAsync();
        }

        public async Task<Movie> CreateAsync(Movie movie)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task<Movie?> UpdateAsync(int id, Movie movie)
        {
            var existingMovie = await _context.Movies.FindAsync(id);

            if (existingMovie == null)
            {
                return null;
            }

            existingMovie.Title = movie.Title;
            existingMovie.Year = movie.Year;
            existingMovie.Rating = movie.Rating;
            existingMovie.GenreId = movie.GenreId;
            existingMovie.DirectorId = movie.DirectorId;

            await _context.SaveChangesAsync();
            return existingMovie;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return false;
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
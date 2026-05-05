using FilmCatalogApi.Models;
using FilmCatalogApi.Repositories.Interfaces;
using FilmCatalogApi.Services.Interfaces;

namespace FilmCatalogApi.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;

        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _movieRepository.GetAllAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _movieRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Movie>> GetByGenreAsync(string genreName)
        {
            return await _movieRepository.GetByGenreAsync(genreName);
        }

        public async Task<IEnumerable<Movie>> GetTopAsync(int count)
        {
            return await _movieRepository.GetTopAsync(count);
        }

        public async Task<IEnumerable<Movie>> GetByYearAsync(int year)
        {
            return await _movieRepository.GetByYearAsync(year);
        }

        public async Task<Movie> CreateAsync(Movie movie)
        {
            return await _movieRepository.CreateAsync(movie);
        }

        public async Task<Movie?> UpdateAsync(int id, Movie movie)
        {
            return await _movieRepository.UpdateAsync(id, movie);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _movieRepository.DeleteAsync(id);
        }
    }
}
using FilmCatalogApi.Models;

namespace FilmCatalogApi.Repositories.Interfaces
{
    public interface IMovieRepository
    {
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<Movie?> GetByIdAsync(int id);
        Task<IEnumerable<Movie>> GetByGenreAsync(string genreName);
        Task<IEnumerable<Movie>> GetTopAsync(int count);
        Task<IEnumerable<Movie>> GetByYearAsync(int year);

        Task<Movie> CreateAsync(Movie movie);
        Task<Movie?> UpdateAsync(int id, Movie movie);
        Task<bool> DeleteAsync(int id);
    }
}
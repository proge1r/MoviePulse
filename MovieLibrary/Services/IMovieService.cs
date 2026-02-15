using MovieLibrary.Models;

namespace MovieLibrary.Services;

public interface IMovieService
{
    Task<MovieResponse> GetMoviesAsync(string? query, int page = 1);
    Task<Movie> GetMovieDetailsAsync(int id);
    Task<List<Movie>> GetSimilarMoviesAsync(int id);
}
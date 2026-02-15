using MovieLibrary.Models;
using MovieLibrary.Services;
using System.Text.Json;

public class TMDBService : IMovieService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public TMDBService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        // Здесь мы берем чистый ключ. Убедись, что в файле настройки он без кавычек внутри строки!
        _apiKey = (config["TMDB:ApiKey"] ?? "").Trim();
    }

    public async Task<MovieResponse> GetMoviesAsync(string? query, int page = 1)
    {
        // Передаем ключ прямо в URL параметром api_key
        var endpoint = string.IsNullOrWhiteSpace(query)
            ? $"movie/popular?api_key={_apiKey}&page={page}"
            : $"search/movie?api_key={_apiKey}&query={Uri.EscapeDataString(query)}&page={page}";

        var response = await _httpClient.GetAsync(endpoint);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<MovieResponse>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new MovieResponse();
    }

    public async Task<Movie> GetMovieDetailsAsync(int id)
    {
        var response = await _httpClient.GetAsync($"movie/{id}?api_key={_apiKey}");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<Movie>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new Movie();
    }

    public async Task<List<Movie>> GetSimilarMoviesAsync(int id)
    {
        var response = await _httpClient.GetAsync($"movie/{id}/similar?api_key={_apiKey}");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<MovieResponse>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return result?.Results?.Take(5).ToList() ?? new List<Movie>();
    }
}
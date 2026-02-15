using System.Text.Json.Serialization;

namespace MovieLibrary.Models;

public class MovieResponse
{
    public int Page { get; set; }

    public List<Movie> Results { get; set; } = new();

    [JsonPropertyName("total_pages")]
    public int TotalPages { get; set; }

    [JsonPropertyName("total_results")]
    public int TotalResults { get; set; }
}
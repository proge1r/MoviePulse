using Microsoft.AspNetCore.Mvc;
using MovieLibrary.Models;
using MovieLibrary.Services;
using System.Diagnostics;

namespace MovieLibrary.Controllers;

public class MovieController : Controller
{
    private readonly IMovieService _movieService;

    public MovieController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    // Главная страница: Популярные, Поиск и Пагинация
    public async Task<IActionResult> Index(string? searchQuery, int page = 1)
    {
        // try {
        var response = await _movieService.GetMoviesAsync(searchQuery, page);

        ViewBag.CurrentSearch = searchQuery;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = response.TotalPages;

        return View(response);
        // } catch { return RedirectToAction("Error"); }
    }

    // Детальная информация + 5 похожих фильмов
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var movie = await _movieService.GetMovieDetailsAsync(id);
            var similarMovies = await _movieService.GetSimilarMoviesAsync(id);

            // Используем ViewBag для передачи похожих фильмов в ту же View
            ViewBag.SimilarMovies = similarMovies;

            return View(movie);
        }
        catch (Exception)
        {
            return RedirectToAction("Error");
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
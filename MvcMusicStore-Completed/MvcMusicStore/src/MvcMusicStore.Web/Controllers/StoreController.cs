using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Application.Interfaces;

namespace MvcMusicStore.Web.Controllers;

public class StoreController : Controller
{
    private readonly IGenreService _genreService;
    private readonly IAlbumService _albumService;

    public StoreController(IGenreService genreService, IAlbumService albumService)
    {
        _genreService = genreService;
        _albumService = albumService;
    }

    // GET: /Store/
    public async Task<IActionResult> Index()
    {
        var genres = await _genreService.GetAllGenresAsync();
        return View(genres);
    }

    // GET: /Store/Browse?genre=Disco
    public async Task<IActionResult> Browse(string genre)
    {
        var genreModel = await _genreService.GetGenreByNameAsync(genre);
        if (genreModel == null)
            return NotFound();

        return View(genreModel);
    }

    // GET: /Store/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var album = await _albumService.GetAlbumByIdAsync(id);
        if (album == null)
            return NotFound();

        return View(album);
    }

    // GET: /Store/GenreMenu - replaces [ChildActionOnly] with ViewComponent pattern
    public async Task<IActionResult> GenreMenu()
    {
        var genres = await _genreService.GetAllGenresAsync();
        return PartialView(genres);
    }
}

using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Application.Interfaces;

namespace MvcMusicStore.Web.Controllers;

public class HomeController : Controller
{
    private readonly IAlbumService _albumService;

    public HomeController(IAlbumService albumService)
    {
        _albumService = albumService;
    }

    // GET: /Home/
    public async Task<IActionResult> Index()
    {
        var albums = await _albumService.GetTopSellingAlbumsAsync(5);
        return View(albums);
    }

    public IActionResult Error()
    {
        return View();
    }
}

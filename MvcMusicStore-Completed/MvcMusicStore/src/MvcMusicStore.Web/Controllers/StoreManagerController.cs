using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcMusicStore.Application.Interfaces;
using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Web.Controllers;

[Authorize(Roles = "Administrator")]
public class StoreManagerController : Controller
{
    private readonly IAlbumService _albumService;
    private readonly IGenreService _genreService;
    private readonly IArtistService _artistService;

    public StoreManagerController(
        IAlbumService albumService,
        IGenreService genreService,
        IArtistService artistService)
    {
        _albumService = albumService;
        _genreService = genreService;
        _artistService = artistService;
    }

    // GET: /StoreManager/
    public async Task<IActionResult> Index()
    {
        var albums = await _albumService.GetAllAlbumsAsync();
        return View(albums);
    }

    // GET: /StoreManager/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var album = await _albumService.GetAlbumByIdAsync(id);
        if (album == null)
            return NotFound();

        return View(album);
    }

    // GET: /StoreManager/Create
    public async Task<IActionResult> Create()
    {
        var genres = await _genreService.GetAllGenresAsync();
        var artists = await _artistService.GetAllArtistsAsync();
        ViewBag.GenreId = new SelectList(genres, "GenreId", "Name");
        ViewBag.ArtistId = new SelectList(artists, "ArtistId", "Name");
        return View();
    }

    // POST: /StoreManager/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("GenreId,ArtistId,Title,Price,AlbumArtUrl")] Album album)
    {
        if (ModelState.IsValid)
        {
            await _albumService.CreateAlbumAsync(album);
            return RedirectToAction("Index");
        }

        var genres = await _genreService.GetAllGenresAsync();
        var artists = await _artistService.GetAllArtistsAsync();
        ViewBag.GenreId = new SelectList(genres, "GenreId", "Name", album.GenreId);
        ViewBag.ArtistId = new SelectList(artists, "ArtistId", "Name", album.ArtistId);
        return View(album);
    }

    // GET: /StoreManager/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var album = await _albumService.GetAlbumByIdAsync(id);
        if (album == null)
            return NotFound();

        var genres = await _genreService.GetAllGenresAsync();
        var artists = await _artistService.GetAllArtistsAsync();
        ViewBag.GenreId = new SelectList(genres, "GenreId", "Name", album.GenreId);
        ViewBag.ArtistId = new SelectList(artists, "ArtistId", "Name", album.ArtistId);
        return View(album);
    }

    // POST: /StoreManager/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("AlbumId,GenreId,ArtistId,Title,Price,AlbumArtUrl")] Album album)
    {
        if (id != album.AlbumId)
            return NotFound();

        if (ModelState.IsValid)
        {
            await _albumService.UpdateAlbumAsync(album);
            return RedirectToAction("Index");
        }

        var genres = await _genreService.GetAllGenresAsync();
        var artists = await _artistService.GetAllArtistsAsync();
        ViewBag.GenreId = new SelectList(genres, "GenreId", "Name", album.GenreId);
        ViewBag.ArtistId = new SelectList(artists, "ArtistId", "Name", album.ArtistId);
        return View(album);
    }

    // GET: /StoreManager/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var album = await _albumService.GetAlbumByIdAsync(id);
        if (album == null)
            return NotFound();

        return View(album);
    }

    // POST: /StoreManager/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _albumService.DeleteAlbumAsync(id);
        return RedirectToAction("Index");
    }
}

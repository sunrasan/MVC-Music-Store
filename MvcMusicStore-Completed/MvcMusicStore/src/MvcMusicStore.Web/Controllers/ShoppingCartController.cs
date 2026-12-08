using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Application.Interfaces;
using MvcMusicStore.Web.ViewModels;

namespace MvcMusicStore.Web.Controllers;

public class ShoppingCartController : Controller
{
    private const string CartSessionKey = "CartId";
    private readonly IShoppingCartService _cartService;

    public ShoppingCartController(IShoppingCartService cartService)
    {
        _cartService = cartService;
    }

    private string GetCartId()
    {
        if (HttpContext.Session.GetString(CartSessionKey) == null)
        {
            if (!string.IsNullOrWhiteSpace(User.Identity?.Name))
            {
                HttpContext.Session.SetString(CartSessionKey, User.Identity.Name);
            }
            else
            {
                var tempCartId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString(CartSessionKey, tempCartId);
            }
        }
        return HttpContext.Session.GetString(CartSessionKey)!;
    }

    // GET: /ShoppingCart/
    public async Task<IActionResult> Index()
    {
        var cartId = GetCartId();
        var viewModel = new ShoppingCartViewModel
        {
            CartItems = await _cartService.GetCartItemsAsync(cartId),
            CartTotal = await _cartService.GetCartTotalAsync(cartId)
        };
        return View(viewModel);
    }

    // GET: /Store/AddToCart/5
    public async Task<IActionResult> AddToCart(int id)
    {
        var cartId = GetCartId();
        await _cartService.AddToCartAsync(cartId, id);
        return RedirectToAction("Index");
    }

    // AJAX POST: /ShoppingCart/RemoveFromCart/5
    [HttpPost]
    public async Task<IActionResult> RemoveFromCart(int id)
    {
        var cartId = GetCartId();
        int itemCount = await _cartService.RemoveFromCartAsync(cartId, id);
        int cartCount = await _cartService.GetCartCountAsync(cartId);
        decimal cartTotal = await _cartService.GetCartTotalAsync(cartId);

        var results = new ShoppingCartRemoveViewModel
        {
            Message = "Item has been removed from your shopping cart.",
            CartTotal = cartTotal,
            CartCount = cartCount,
            ItemCount = itemCount,
            DeleteId = id
        };

        return Json(results);
    }

    // GET: /ShoppingCart/CartSummary
    public async Task<IActionResult> CartSummary()
    {
        var cartId = GetCartId();
        int cartCount = await _cartService.GetCartCountAsync(cartId);
        ViewData["CartCount"] = cartCount;
        return PartialView("CartSummary");
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Application.Interfaces;
using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Web.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private const string PromoCode = "FREE";
    private const string CartSessionKey = "CartId";

    private readonly IShoppingCartService _cartService;
    private readonly IOrderService _orderService;

    public CheckoutController(IShoppingCartService cartService, IOrderService orderService)
    {
        _cartService = cartService;
        _orderService = orderService;
    }

    private string GetCartId()
    {
        return HttpContext.Session.GetString(CartSessionKey)
            ?? User.Identity?.Name
            ?? string.Empty;
    }

    // GET: /Checkout/AddressAndPayment
    public IActionResult AddressAndPayment()
    {
        return View();
    }

    // POST: /Checkout/AddressAndPayment
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddressAndPayment(Order order, [FromForm] string PromoCode)
    {
        if (!ModelState.IsValid)
            return View(order);

        if (!string.Equals(PromoCode, CheckoutController.PromoCode, StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("PromoCode", "Invalid promo code.");
            return View(order);
        }

        try
        {
            order.Username = User.Identity!.Name!;
            order.OrderDate = DateTime.UtcNow;

            var cartId = GetCartId();
            int orderId = await _cartService.CreateOrderAsync(cartId, order);

            return RedirectToAction("Complete", new { id = orderId });
        }
        catch
        {
            return View(order);
        }
    }

    // GET: /Checkout/Complete
    public async Task<IActionResult> Complete(int id)
    {
        bool isValid = await _orderService.OrderBelongsToUserAsync(id, User.Identity!.Name!);

        if (isValid)
            return View(id);
        else
            return View("Error");
    }
}

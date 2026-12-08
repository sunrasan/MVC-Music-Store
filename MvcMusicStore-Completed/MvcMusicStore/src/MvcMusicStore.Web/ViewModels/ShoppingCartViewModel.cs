using MvcMusicStore.Domain.Entities;

namespace MvcMusicStore.Web.ViewModels;

public class ShoppingCartViewModel
{
    public List<Cart> CartItems { get; set; } = new();
    public decimal CartTotal { get; set; }
}

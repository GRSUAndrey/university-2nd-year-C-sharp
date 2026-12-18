using Microsoft.AspNetCore.Mvc;

namespace WebLabsV06.Controllers;

/// <summary>
/// Демонстрационная страница корзины для проверки ссылки компонента Cart.
/// </summary>
public class CartController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Корзина";
        return View();
    }
}

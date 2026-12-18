using Microsoft.AspNetCore.Mvc;

namespace WebLabsV06.Controllers;

/// <summary>
/// Демонстрационные страницы каталога и пользовательских товаров.
/// Постоянное хранение товаров не входит в лабораторную работу №3.
/// </summary>
public class ProductController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Каталог";
        return View();
    }

    public IActionResult UserProducts()
    {
        ViewData["Title"] = "Мои товары";
        return View();
    }
}

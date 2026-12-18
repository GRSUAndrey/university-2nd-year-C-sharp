using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebLabsV06.Models;

namespace WebLabsV06.Controllers;

public class HomeController : Controller
{
    private readonly List<ListDemo> _listDemo = new()
    {
        new ListDemo { ListItemValue = 1, ListItemText = "Item 1" },
        new ListDemo { ListItemValue = 2, ListItemText = "Item 2" },
        new ListDemo { ListItemValue = 3, ListItemText = "Item 3" }
    };

    public IActionResult Index(int? selectedItem)
    {
        ViewData["Title"] = "Главная страница";
        ViewData["Text"] = "Лабораторная работа №2";
        ViewData["Lst"] = new SelectList(
            _listDemo,
            nameof(ListDemo.ListItemValue),
            nameof(ListDemo.ListItemText),
            selectedItem);
        ViewData["SelectedValue"] = selectedItem;

        return View();
    }

    public IActionResult Error()
    {
        ViewData["Title"] = "Ошибка";
        return View();
    }
}

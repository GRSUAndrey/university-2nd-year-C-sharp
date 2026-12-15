using Microsoft.AspNetCore.Mvc;
using WebLabsV06.Models;

namespace WebLabsV06.Components;

/// <summary>
/// Компонент главного меню. Выделяет пункт, соответствующий текущему маршруту.
/// </summary>
public class MenuViewComponent : ViewComponent
{
    private readonly List<MenuItem> _menuItems = new()
    {
        new MenuItem
        {
            Controller = "Home",
            Action = "Index",
            Text = "Lab 2"
        },
        new MenuItem
        {
            Controller = "Product",
            Action = "Index",
            Text = "Каталог"
        },
        new MenuItem
        {
            IsPage = true,
            Area = "Admin",
            Page = "/Index",
            Text = "Администрирование"
        }
    };

    public IViewComponentResult Invoke()
    {
        var routeValues = ViewContext.RouteData.Values;
        var currentController = Convert.ToString(routeValues["controller"]) ?? string.Empty;
        var currentAction = Convert.ToString(routeValues["action"]) ?? string.Empty;
        var currentArea = Convert.ToString(routeValues["area"]) ?? string.Empty;
        var currentPage = NormalizePage(Convert.ToString(routeValues["page"]));

        foreach (var item in _menuItems)
        {
            var itemArea = item.Area ?? string.Empty;

            if (item.IsPage)
            {
                item.Active = string.Equals(currentArea, itemArea, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(currentPage, NormalizePage(item.Page), StringComparison.OrdinalIgnoreCase)
                    ? "active"
                    : string.Empty;
            }
            else
            {
                item.Active = string.Equals(currentArea, itemArea, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(currentController, item.Controller, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(currentAction, item.Action, StringComparison.OrdinalIgnoreCase)
                    ? "active"
                    : string.Empty;
            }
        }

        return View(_menuItems);
    }

    private static string NormalizePage(string? page)
    {
        return (page ?? string.Empty).Trim().TrimStart('~');
    }
}

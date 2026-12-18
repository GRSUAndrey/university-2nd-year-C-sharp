using Microsoft.AspNetCore.Mvc;

namespace WebLabsV06.Components;

/// <summary>Компонент отображения ссылки на корзину заказа.</summary>
public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}

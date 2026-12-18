namespace WebLabsV06.Models;

/// <summary>Описание одного пункта навигационного меню.</summary>
public class MenuItem
{
    // Признак Razor Page (true) или действия MVC-контроллера (false).
    public bool IsPage { get; set; }

    public string Text { get; set; } = string.Empty;
    public string Controller { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Page { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;

    // CSS-класс активного пункта меню.
    public string Active { get; set; } = string.Empty;
}

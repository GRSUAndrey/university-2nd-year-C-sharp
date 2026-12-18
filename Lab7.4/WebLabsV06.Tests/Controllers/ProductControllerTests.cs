using Microsoft.AspNetCore.Mvc;
using Xunit;
using WebLabsV06.Controllers;

namespace WebLabsV06.Tests.Controllers;

public class ProductControllerTests
{
    [Fact]
    public void Index_ReturnsViewAndSetsCatalogTitle()
    {
        // Arrange
        var controller = new ProductController();

        // Act
        var result = controller.Index();

        // Assert
        Assert.IsType<ViewResult>(result);
        Assert.Equal("Каталог", controller.ViewData["Title"]);
    }

    [Fact]
    public void UserProducts_ReturnsViewAndSetsTitle()
    {
        // Arrange
        var controller = new ProductController();

        // Act
        var result = controller.UserProducts();

        // Assert
        Assert.IsType<ViewResult>(result);
        Assert.Equal("Мои товары", controller.ViewData["Title"]);
    }
}

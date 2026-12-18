using Microsoft.AspNetCore.Mvc;
using Xunit;
using WebLabsV06.Controllers;

namespace WebLabsV06.Tests.Controllers;

public class CartControllerTests
{
    [Fact]
    public void Index_ReturnsViewAndSetsCartTitle()
    {
        // Arrange
        var controller = new CartController();

        // Act
        var result = controller.Index();

        // Assert
        Assert.IsType<ViewResult>(result);
        Assert.Equal("Корзина", controller.ViewData["Title"]);
    }
}

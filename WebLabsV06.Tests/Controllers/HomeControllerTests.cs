using Microsoft.AspNetCore.Mvc;
using Xunit;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using WebLabsV06.Controllers;
using WebLabsV06.Models;

namespace WebLabsV06.Tests.Controllers;

public class HomeControllerTests
{
    [Fact]
    public void Index_ReturnsViewResult()
    {
        // Arrange
        var controller = new HomeController();

        // Act
        var result = controller.Index(selectedItem: null);

        // Assert
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public void Index_SetsPageTitleAndDescription()
    {
        // Arrange
        var controller = new HomeController();

        // Act
        controller.Index(selectedItem: null);

        // Assert
        Assert.Equal("Главная страница", controller.ViewData["Title"]);
        Assert.Equal("Лабораторная работа №2", controller.ViewData["Text"]);
    }

    [Fact]
    public void Index_PopulatesSelectListWithThreeExpectedItems()
    {
        // Arrange
        var controller = new HomeController();

        // Act
        controller.Index(selectedItem: null);
        var selectList = Assert.IsType<SelectList>(controller.ViewData["Lst"]);
        var items = selectList.Items.Cast<ListDemo>().ToArray();

        // SelectList.Items contains the original data objects.
        // MVC converts them to SelectListItem objects when rendering the view.
        Assert.Equal(nameof(ListDemo.ListItemValue), selectList.DataValueField);
        Assert.Equal(nameof(ListDemo.ListItemText), selectList.DataTextField);
        Assert.Collection(
            items,
            item =>
            {
                Assert.Equal(1, item.ListItemValue);
                Assert.Equal("Item 1", item.ListItemText);
            },
            item =>
            {
                Assert.Equal(2, item.ListItemValue);
                Assert.Equal("Item 2", item.ListItemText);
            },
            item =>
            {
                Assert.Equal(3, item.ListItemValue);
                Assert.Equal("Item 3", item.ListItemText);
            });
    }

    [Fact]
    public void Index_PreservesSelectedItem()
    {
        // Arrange
        var controller = new HomeController();

        // Act
        controller.Index(selectedItem: 2);

        // Assert
        Assert.Equal(2, controller.ViewData["SelectedValue"]);
        var selectList = Assert.IsType<SelectList>(controller.ViewData["Lst"]);
        Assert.Equal(2, selectList.SelectedValue);
    }

    [Fact]
    public void Index_WithNoSelectedItem_LeavesSelectedValueNull()
    {
        // Arrange
        var controller = new HomeController();

        // Act
        controller.Index(selectedItem: null);

        // Assert
        Assert.Null(controller.ViewData["SelectedValue"]);
    }

    [Fact]
    public void Error_ReturnsViewAndSetsTitle()
    {
        // Arrange
        var controller = new HomeController();

        // Act
        var result = controller.Error();

        // Assert
        Assert.IsType<ViewResult>(result);
        Assert.Equal("Ошибка", controller.ViewData["Title"]);
    }
}

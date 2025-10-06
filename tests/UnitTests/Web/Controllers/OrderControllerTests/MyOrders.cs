using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.eShopWeb.Web.Controllers;
using Microsoft.eShopWeb.Web.Features.MyOrders;
using Microsoft.eShopWeb.Web.ViewModels;
using NSubstitute;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.Web.Controllers.OrderControllerTests;

public class MyOrders
{
    [Fact]
    public async Task ReturnsViewWithOrders_WhenUserNamePresent()
    {
        // Arrange
        var mediator = Substitute.For<IMediator>();
        var controller = new OrderController(mediator);
        var userName = "testuser@example.com";
        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, userName) }, "TestAuthType");
        var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };

        var orders = new List<OrderViewModel>
        {
            new OrderViewModel { OrderNumber = 42, OrderDate = DateTimeOffset.UtcNow, Total = 12.34m }
        };

        mediator
            .Send(Arg.Any<GetMyOrders>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<OrderViewModel>>(orders));

        // Act
        var result = await controller.MyOrders();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<OrderViewModel>>(viewResult.Model);
        Assert.Same(orders, model);

        await mediator.Received(1)
            .Send(Arg.Is<GetMyOrders>(req => req.UserName == userName), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ThrowsArgumentNullException_WhenUserNameNull()
    {
        // Arrange
        var mediator = Substitute.For<IMediator>();
        var controller = new OrderController(mediator);
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

        // Act + Assert
        var ex = await Assert.ThrowsAsync<ArgumentNullException>(() => controller.MyOrders());
        Assert.Equal("Name", ex.ParamName);
    }
}

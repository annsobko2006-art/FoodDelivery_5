using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.BLL.Features.Orders;
using FoodDelivery.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Tests;

public class StartCookingHandlerTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private StartCookingHandler Handler() =>
        new(_db.Context, TestData.CurrentUser(1, RoleNames.Staff));

    private async Task<Order> AddOrderWithDishAsync(decimal price, decimal minOrderAmount)
    {
        var dish = TestData.AddDish(_db.Context,
            TestData.AddRestaurant(_db.Context, minOrderAmount), price);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        order.Items.Add(new OrderItem { Dish = dish, Quantity = 1, UnitPrice = price });
        await _db.Context.SaveChangesAsync();
        return order;
    }

    [Fact]
    public async Task Handle_EnoughAmount_ChangesStatusToCooking()
    {
        var order = await AddOrderWithDishAsync(price: 200, minOrderAmount: 100);

        await Handler().Handle(new StartCookingCommand(order.Id), CancellationToken.None);

        _db.Context.ChangeTracker.Clear();
        var saved = await _db.Context.Orders.SingleAsync();
        Assert.Equal(OrderStatus.Cooking, saved.Status);
    }

    [Fact]
    public async Task Handle_OrderNotFound_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            Handler().Handle(new StartCookingCommand(999), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_AmountBelowMinimum_ThrowsBusinessRule()
    {
        var order = await AddOrderWithDishAsync(price: 50, minOrderAmount: 100);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            Handler().Handle(new StartCookingCommand(order.Id), CancellationToken.None));
    }
}

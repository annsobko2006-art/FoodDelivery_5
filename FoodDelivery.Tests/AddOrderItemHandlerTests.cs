using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.BLL.Features.Orders;
using FoodDelivery.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Tests;

public class AddOrderItemHandlerTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private AddOrderItemHandler Handler() =>
        new(_db.Context, TestData.CurrentUser(1, RoleNames.Staff));

    [Fact]
    public async Task Handle_ValidDish_AddsItem()
    {
        var dish = TestData.AddDish(_db.Context, TestData.AddRestaurant(_db.Context), price: 150);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        await _db.Context.SaveChangesAsync();

        var result = await Handler().Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(dish.Id, 2)), CancellationToken.None);

        _db.Context.ChangeTracker.Clear();
        var saved = await _db.Context.OrderItems.SingleAsync();
        Assert.Equal(result.Id, saved.Id);
        Assert.Equal(2, saved.Quantity);
        Assert.Equal(150m, saved.UnitPrice);
    }

    [Fact]
    public async Task Handle_OrderNotFound_ThrowsNotFound()
    {
        var dish = TestData.AddDish(_db.Context, TestData.AddRestaurant(_db.Context));
        await _db.Context.SaveChangesAsync();

        await Assert.ThrowsAsync<NotFoundException>(() => Handler().Handle(
            new AddOrderItemCommand(999, new AddOrderItemDto(dish.Id, 1)), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_DishFromOtherRestaurant_ThrowsBusinessRule()
    {
        var first = TestData.AddDish(_db.Context, TestData.AddRestaurant(_db.Context));
        var other = TestData.AddDish(_db.Context, TestData.AddRestaurant(_db.Context));
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        order.Items.Add(new OrderItem { Dish = first, Quantity = 1, UnitPrice = first.Price });
        await _db.Context.SaveChangesAsync();

        await Assert.ThrowsAsync<BusinessRuleException>(() => Handler().Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(other.Id, 1)), CancellationToken.None));
    }
}

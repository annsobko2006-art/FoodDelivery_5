using FoodDelivery.BLL.Common;
using System.ComponentModel.DataAnnotations;
using FoodDelivery.DAL.Entities;

namespace FoodDelivery.BLL.Dtos;

public record OrderListItemDto(int Id, string CustomerName, string? RestaurantName,
    DateTime CreatedAt, OrderStatus Status, decimal Total);

public record OrderItemDto(int Id, int DishId, string DishName, int Quantity, decimal UnitPrice)
{
    public decimal LineTotal => Quantity * UnitPrice;
}

public record OrderDetailsDto(int Id, int CustomerId, string CustomerName, string DeliveryAddress,
    DateTime CreatedAt, OrderStatus Status, List<OrderItemDto> Items)
{
    public decimal Total => Items.Sum(i => i.LineTotal);
}

public class OrderQuery : PageQuery
{
    public OrderQuery() => Desc = true; // спочатку нові

    public OrderStatus? Status { get; set; }
    public int? RestaurantId { get; set; }
}

public record CreateOrderDto(
    [Range(1, int.MaxValue)] int? CustomerId, // обов’язковий лише для Staff і Admin
    [StringLength(200, MinimumLength = 5)] string? DeliveryAddress);

public record AddOrderItemDto(
    [Range(1, int.MaxValue)] int DishId,
    [Range(1, 20)] int Quantity);

public record UpdateOrderItemDto(
    [Range(1, 20)] int Quantity);

using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

internal static class OrderAccess
{
    public static Task<int?> FindCurrentCustomerIdAsync(AppDbContext db, ICurrentUser user, CancellationToken ct) =>
        db.Customers
            .Where(c => c.UserId == user.UserId)
            .Select(c => (int?)c.Id)
            .FirstOrDefaultAsync(ct);

    // null: без обмеження (Staff, Admin), інакше id профілю клієнта
    public static async Task<int?> GetOwnCustomerIdAsync(AppDbContext db, ICurrentUser user, CancellationToken ct)
    {
        if (user.IsStaff()) return null;

        return await FindCurrentCustomerIdAsync(db, user, ct)
            ?? throw new ForbiddenException("Обліковий запис не має профілю клієнта");
    }

    public static async Task EnsureOwnerAsync(AppDbContext db, ICurrentUser user, int customerId, CancellationToken ct)
    {
        var ownCustomerId = await GetOwnCustomerIdAsync(db, user, ct);
        if (ownCustomerId is not null && ownCustomerId != customerId)
            throw new ForbiddenException("Замовлення належить іншому клієнту");
    }

    // 404, якщо замовлення немає; 403, якщо воно чуже
    public static async Task<Order> FindOrderAsync(AppDbContext db, ICurrentUser user, int id, CancellationToken ct)
    {
        var order = await db.Orders.FindAsync([id], ct)
            ?? throw new NotFoundException("Замовлення", id);
        await EnsureOwnerAsync(db, user, order.CustomerId, ct);
        return order;
    }

    public static async Task<OrderItem> FindItemAsync(AppDbContext db, int orderId, int lineId, CancellationToken ct) =>
        await db.OrderItems.FirstOrDefaultAsync(i => i.Id == lineId && i.OrderId == orderId, ct)
            ?? throw new NotFoundException("Позиція замовлення", lineId);

    public static void EnsureItemsEditable(Order order)
    {
        if (order.Status != OrderStatus.New)
            throw new ConflictException(
                $"Позиції можна змінювати лише зі статусом New, поточний статус: {order.Status}");
    }

    public static void EnsureStatus(Order order, OrderStatus from, OrderStatus to)
    {
        if (order.Status != from)
            throw new ConflictException($"Перехід {order.Status} → {to} недопустимий");
    }

    public static Task<OrderDetailsDto?> LoadDetailsAsync(AppDbContext db, int id, CancellationToken ct) =>
        db.Orders
            .Where(o => o.Id == id)
            .Select(o => new OrderDetailsDto(
                o.Id, o.CustomerId, o.Customer.FullName, o.DeliveryAddress, o.CreatedAt, o.Status,
                o.Items
                    .OrderBy(i => i.Id)
                    .Select(i => new OrderItemDto(i.Id, i.DishId, i.Dish.Name, i.Quantity, i.UnitPrice))
                    .ToList()))
            .FirstOrDefaultAsync(ct);

    public static async Task<PagedResult<OrderListItemDto>> QueryOrdersAsync(
        AppDbContext db, OrderQuery query, int? customerId, CancellationToken ct)
    {
        IQueryable<Order> orders = db.Orders;

        if (customerId is not null)
            orders = orders.Where(o => o.CustomerId == customerId);

        if (query.Status is not null)
            orders = orders.Where(o => o.Status == query.Status);

        if (query.RestaurantId is not null)
            orders = orders.Where(o => o.Items.Any(i => i.Dish.RestaurantId == query.RestaurantId));

        orders = query.Desc
            ? orders.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
            : orders.OrderBy(o => o.CreatedAt).ThenBy(o => o.Id);

        return await orders
            .Select(o => new OrderListItemDto(
                o.Id,
                o.Customer.FullName,
                o.Items.Select(i => i.Dish.Restaurant.Name).FirstOrDefault(),
                o.CreatedAt,
                o.Status,
                (decimal)o.Items.Sum(i => i.Quantity * (double)i.UnitPrice)))
            .ToPagedResultAsync(query, ct);
    }
}

using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record AddOrderItemCommand(int OrderId, AddOrderItemDto Dto) : IRequest<OrderItemDto>;

public class AddOrderItemHandler : IRequestHandler<AddOrderItemCommand, OrderItemDto>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public AddOrderItemHandler(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task<OrderItemDto> Handle(AddOrderItemCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var order = await OrderAccess.FindOrderAsync(_db, _user, request.OrderId, ct);
        OrderAccess.EnsureItemsEditable(order);

        var dish = await _db.Dishes.Include(d => d.Restaurant).FirstOrDefaultAsync(d => d.Id == dto.DishId, ct)
            ?? throw new NotFoundException("Страва", dto.DishId);

        // Правило: усі страви замовлення з одного ресторану (для першої страви не перевіряється)
        var restaurantId = await _db.OrderItems
            .Where(i => i.OrderId == order.Id)
            .OrderBy(i => i.Id)
            .Select(i => (int?)i.Dish.RestaurantId)
            .FirstOrDefaultAsync(ct);
        if (restaurantId is not null && restaurantId != dish.RestaurantId)
            throw new BusinessRuleException(
                $"Страва «{dish.Name}» з ресторану «{dish.Restaurant.Name}», а замовлення містить страви іншого ресторану");

        // Правило: страва доступна, а ресторан відкритий
        if (!dish.IsAvailable)
            throw new BusinessRuleException($"Страва «{dish.Name}» зараз недоступна");
        if (!dish.Restaurant.IsOpen)
            throw new BusinessRuleException($"Ресторан «{dish.Restaurant.Name}» зараз зачинений");

        if (await _db.OrderItems.AnyAsync(i => i.OrderId == order.Id && i.DishId == dish.Id, ct))
            throw new ConflictException("Ця страва вже є в замовленні, змініть її кількість");

        var item = new OrderItem
        {
            OrderId = order.Id,
            DishId = dish.Id,
            Quantity = dto.Quantity,
            UnitPrice = dish.Price,
        };
        _db.OrderItems.Add(item);
        await _db.SaveChangesAsync(ct);

        return new OrderItemDto(item.Id, dish.Id, dish.Name, item.Quantity, item.UnitPrice);
    }
}

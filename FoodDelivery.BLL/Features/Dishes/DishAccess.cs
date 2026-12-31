using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Dishes;

internal static class DishAccess
{
    public static async Task<Dish> FindAsync(AppDbContext db, int id, CancellationToken ct) =>
        await db.Dishes.FindAsync([id], ct)
            ?? throw new NotFoundException("Страва", id);

    public static async Task CheckAsync(AppDbContext db, SaveDishDto dto, int? id, CancellationToken ct)
    {
        if (!await db.Restaurants.AnyAsync(r => r.Id == dto.RestaurantId, ct))
            throw new NotFoundException("Ресторан", dto.RestaurantId);

        if (await db.Dishes.AnyAsync(d => d.RestaurantId == dto.RestaurantId
                && d.Name == dto.Name && d.Id != id, ct))
            throw new ConflictException($"Страва «{dto.Name}» уже є в цьому ресторані");
    }
}

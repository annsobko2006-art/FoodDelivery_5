using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

internal static class RestaurantAccess
{
    public static async Task<Restaurant> FindAsync(AppDbContext db, int id, CancellationToken ct) =>
        await db.Restaurants.FindAsync([id], ct)
            ?? throw new NotFoundException("Ресторан", id);
}

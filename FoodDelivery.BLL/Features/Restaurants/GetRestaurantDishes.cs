using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record GetRestaurantDishesQuery(int Id) : IRequest<List<DishDto>>;

public class GetRestaurantDishesHandler : IRequestHandler<GetRestaurantDishesQuery, List<DishDto>>
{
    private readonly AppDbContext _db;

    public GetRestaurantDishesHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<DishDto>> Handle(GetRestaurantDishesQuery request, CancellationToken ct)
    {
        await RestaurantAccess.FindAsync(_db, request.Id, ct);

        return await _db.Dishes.Where(d => d.RestaurantId == request.Id)
            .OrderBy(d => (double)d.Price)
            .Select(d => d.ToDto()).ToListAsync(ct);
    }
}

using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record GetRestaurantsQuery(bool OnlyOpen = false) : IRequest<List<RestaurantDto>>;

public class GetRestaurantsHandler : IRequestHandler<GetRestaurantsQuery, List<RestaurantDto>>
{
    private readonly AppDbContext _db;

    public GetRestaurantsHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<RestaurantDto>> Handle(GetRestaurantsQuery request, CancellationToken ct)
    {
        IQueryable<Restaurant> restaurants = _db.Restaurants;
        if (request.OnlyOpen)
            restaurants = restaurants.Where(r => r.IsOpen);

        return await restaurants.OrderBy(r => r.Name).Select(r => r.ToDto()).ToListAsync(ct);
    }
}

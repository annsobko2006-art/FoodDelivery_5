using FoodDelivery.DAL.Entities;

namespace FoodDelivery.Api.Dtos;

public record RestaurantDto(int Id, string Name, string Address, decimal MinOrderAmount, bool IsOpen);
public record SaveRestaurantDto(string Name, string Address, decimal MinOrderAmount, bool IsOpen);

public record DishDto(int Id, int RestaurantId, string Name, string? Description,
    decimal Price, int WeightGrams, bool IsAvailable);
public record SaveDishDto(int RestaurantId, string Name, string? Description,
    decimal Price, int WeightGrams, bool IsAvailable);

public static class MappingExtensions
{
    public static RestaurantDto ToDto(this Restaurant r) =>
        new(r.Id, r.Name, r.Address, r.MinOrderAmount, r.IsOpen);

    public static DishDto ToDto(this Dish d) =>
        new(d.Id, d.RestaurantId, d.Name, d.Description, d.Price, d.WeightGrams, d.IsAvailable);
}
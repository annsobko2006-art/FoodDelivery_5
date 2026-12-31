using FoodDelivery.BLL.Common;
using System.ComponentModel.DataAnnotations;
using FoodDelivery.DAL.Entities;

namespace FoodDelivery.BLL.Dtos;

public record RestaurantDto(int Id, string Name, string Address, decimal MinOrderAmount, bool IsOpen);

public record SaveRestaurantDto(
    [StringLength(100, MinimumLength = 2)] string Name,
    [StringLength(200, MinimumLength = 5)] string Address,
    [Range(0d, 1_000_000d)] decimal MinOrderAmount,
    bool IsOpen);

public record DishDto(int Id, int RestaurantId, string Name, string? Description,
    decimal Price, int WeightGrams, bool IsAvailable);

public record SaveDishDto(
    [Range(1, int.MaxValue)] int RestaurantId,
    [StringLength(100, MinimumLength = 2)] string Name,
    [StringLength(500)] string? Description,
    [Range(0.01, 1_000_000d)] decimal Price,
    [Range(1, 5000)] int WeightGrams,
    bool IsAvailable);

public record DishListItemDto(int Id, string Name, string RestaurantName,
    decimal Price, int WeightGrams, bool IsAvailable);

public record DishDetailsDto(int Id, int RestaurantId, string RestaurantName, string Name,
    string? Description, decimal Price, int WeightGrams, bool IsAvailable);

public class DishQuery : PageQuery
{
    public int? RestaurantId { get; set; }

    [StringLength(100)]
    public string? Search { get; set; }

    public bool OnlyAvailable { get; set; }

    [RegularExpression("^(name|price)$", ErrorMessage = "sortBy: name або price")]
    public string? SortBy { get; set; }
}

public static class MappingExtensions
{
    public static RestaurantDto ToDto(this Restaurant r) =>
        new(r.Id, r.Name, r.Address, r.MinOrderAmount, r.IsOpen);

    public static DishDto ToDto(this Dish d) =>
        new(d.Id, d.RestaurantId, d.Name, d.Description, d.Price, d.WeightGrams, d.IsAvailable);
}

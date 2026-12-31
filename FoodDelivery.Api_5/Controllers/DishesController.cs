using FoodDelivery.Api.Auth;
using FoodDelivery.Api.Dtos;
using FoodDelivery.Api.Errors;
using FoodDelivery.Api.Extensions;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Authorize(Policy = Policies.AdminOnly)]
[Route("api/dishes")]
public class DishesController : ControllerBase
{
    private readonly AppDbContext _db;

    public DishesController(AppDbContext db) => _db = db;

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<DishListItemDto>>> GetAll(
        [FromQuery] DishQuery query, CancellationToken ct)
    {
        IQueryable<Dish> dishes = _db.Dishes;

        if (query.RestaurantId is not null)
            dishes = dishes.Where(d => d.RestaurantId == query.RestaurantId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            dishes = dishes.Where(d => d.Name.ToLower().Contains(search));
        }

        if (query.OnlyAvailable)
            dishes = dishes.Where(d => d.IsAvailable);

        dishes = (query.SortBy, query.Desc) switch
        {
            ("price", false) => dishes.OrderBy(d => (double)d.Price).ThenBy(d => d.Id),
            ("price", true) => dishes.OrderByDescending(d => (double)d.Price).ThenBy(d => d.Id),
            (_, true) => dishes.OrderByDescending(d => d.Name).ThenBy(d => d.Id),
            _ => dishes.OrderBy(d => d.Name).ThenBy(d => d.Id),
        };

        return await dishes
            .Select(d => new DishListItemDto(d.Id, d.Name, d.Restaurant.Name,
                d.Price, d.WeightGrams, d.IsAvailable))
            .ToPagedResultAsync(query, ct);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DishDetailsDto>> GetById(int id, CancellationToken ct)
    {
        var dish = await _db.Dishes
            .Where(d => d.Id == id)
            .Select(d => new DishDetailsDto(d.Id, d.RestaurantId, d.Restaurant.Name, d.Name,
                d.Description, d.Price, d.WeightGrams, d.IsAvailable))
            .FirstOrDefaultAsync(ct);

        return dish ?? throw new NotFoundException("Страва", id);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DishDto>> Create(SaveDishDto dto, CancellationToken ct)
    {
        await CheckDishAsync(dto, null, ct);

        var dish = new Dish
        {
            RestaurantId = dto.RestaurantId,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            WeightGrams = dto.WeightGrams,
            IsAvailable = dto.IsAvailable,
        };
        _db.Dishes.Add(dish);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = dish.Id }, dish.ToDto());
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, SaveDishDto dto, CancellationToken ct)
    {
        var dish = await FindAsync(id, ct);
        await CheckDishAsync(dto, id, ct);

        dish.RestaurantId = dto.RestaurantId;
        dish.Name = dto.Name;
        dish.Description = dto.Description;
        dish.Price = dto.Price;
        dish.WeightGrams = dto.WeightGrams;
        dish.IsAvailable = dto.IsAvailable;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var dish = await FindAsync(id, ct);

        if (await _db.OrderItems.AnyAsync(i => i.DishId == id, ct))
            throw new ConflictException("Не можна видалити страву, яка є в замовленнях");

        _db.Dishes.Remove(dish);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<Dish> FindAsync(int id, CancellationToken ct) =>
        await _db.Dishes.FindAsync([id], ct)
            ?? throw new NotFoundException("Страва", id);

    private async Task CheckDishAsync(SaveDishDto dto, int? id, CancellationToken ct)
    {
        if (!await _db.Restaurants.AnyAsync(r => r.Id == dto.RestaurantId, ct))
            throw new NotFoundException("Ресторан", dto.RestaurantId);

        if (await _db.Dishes.AnyAsync(d => d.RestaurantId == dto.RestaurantId
                && d.Name == dto.Name && d.Id != id, ct))
            throw new ConflictException($"Страва «{dto.Name}» уже є в цьому ресторані");
    }
}

namespace FoodDelivery.Api.Dtos;

public record CustomerListItemDto(int Id, string FullName, string? Email, string Phone,
    string DefaultAddress, int OrdersCount);

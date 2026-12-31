using FoodDelivery.DAL.Entities;

namespace FoodDelivery.BLL.Common;

// Поточний користувач. Реалізація залежить від HTTP і лежить в API
public interface ICurrentUser
{
    int UserId { get; }
    string Role { get; }
}

public static class CurrentUserExtensions
{
    public static bool IsStaff(this ICurrentUser user) =>
        user.Role is RoleNames.Staff or RoleNames.Admin;
}

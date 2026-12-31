using FoodDelivery.BLL.Common;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using Moq;

namespace FoodDelivery.Tests;

public static class TestData
{
    private static int _counter;

    public static Restaurant AddRestaurant(AppDbContext db, decimal minOrderAmount = 100)
    {
        var n = Interlocked.Increment(ref _counter);
        var restaurant = new Restaurant
        {
            Name = $"Ресторан {n}",
            Address = "вул. Тестова, 1",
            MinOrderAmount = minOrderAmount,
            IsOpen = true,
        };
        db.Restaurants.Add(restaurant);
        return restaurant;
    }

    public static Dish AddDish(AppDbContext db, Restaurant restaurant, decimal price = 150)
    {
        var n = Interlocked.Increment(ref _counter);
        var dish = new Dish
        {
            Restaurant = restaurant,
            Name = $"Страва {n}",
            Price = price,
            WeightGrams = 300,
            IsAvailable = true,
        };
        db.Dishes.Add(dish);
        return dish;
    }

    // userId задано: клієнт з обліковим записом Customer з цим id
    public static Customer AddCustomer(AppDbContext db, int? userId = null)
    {
        var n = Interlocked.Increment(ref _counter);
        var customer = new Customer
        {
            FullName = $"Клієнт {n}",
            Phone = "+380501234567",
            DefaultAddress = "вул. Тестова, 2",
        };
        if (userId is not null)
        {
            customer.User = new User
            {
                Id = userId.Value,
                Email = $"customer{n}@test.com",
                PasswordHash = "-",
                RoleId = db.Roles.Single(r => r.Name == RoleNames.Customer).Id,
                CreatedAt = DateTime.UtcNow,
            };
        }

        db.Customers.Add(customer);
        return customer;
    }

    public static Order AddOrder(AppDbContext db, Customer customer)
    {
        var order = new Order
        {
            Customer = customer,
            DeliveryAddress = "вул. Тестова, 3",
            CreatedAt = new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc),
            Status = OrderStatus.New,
        };
        db.Orders.Add(order);
        return order;
    }

    public static ICurrentUser CurrentUser(int userId, string role)
    {
        var mock = new Mock<ICurrentUser>();
        mock.Setup(u => u.UserId).Returns(userId);
        mock.Setup(u => u.Role).Returns(role);
        return mock.Object;
    }
}

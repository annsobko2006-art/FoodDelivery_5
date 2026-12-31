using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Me;

public record GetMeQuery : IRequest<MeDto>;

public class GetMeHandler : IRequestHandler<GetMeQuery, MeDto>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public GetMeHandler(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task<MeDto> Handle(GetMeQuery request, CancellationToken ct)
    {
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == _user.UserId, ct)
            ?? throw new NotFoundException("Користувач", _user.UserId);
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.UserId == _user.UserId, ct);

        return new MeDto(user.Id, user.Email, user.Role.Name, customer?.Id, customer?.FullName);
    }
}

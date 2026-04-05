using BlvckDistrict.API.Data;
using BlvckDistrict.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BlvckDistrict.API.Services;

public interface IUserService
{
    Task<UserProfileDto?> GetProfileAsync(int userId);
    Task<UserProfileDto?> UpdateProfileAsync(int userId, UpdateProfileDto dto);
}

public class UserService : IUserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db) => _db = db;

    public async Task<UserProfileDto?> GetProfileAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        return user is null ? null
            : new UserProfileDto(user.Id, user.Name, user.Email, user.Phone, user.Address, user.CreatedAt);
    }

    public async Task<UserProfileDto?> UpdateProfileAsync(int userId, UpdateProfileDto dto)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null) return null;

        if (dto.Name    is not null) user.Name    = dto.Name;
        if (dto.Phone   is not null) user.Phone   = dto.Phone;
        if (dto.Address is not null) user.Address = dto.Address;

        await _db.SaveChangesAsync();
        return new UserProfileDto(user.Id, user.Name, user.Email, user.Phone, user.Address, user.CreatedAt);
    }
}

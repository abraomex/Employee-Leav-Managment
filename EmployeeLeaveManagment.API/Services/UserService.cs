using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        return await _context.Users
            .Select(user => new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                EmployeeId = user.EmployeeId,
                IsActive = user.IsActive
            })
            .ToListAsync();
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        return await _context.Users
            .Where(user => user.Id == id)
            .Select(user => new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                EmployeeId = user.EmployeeId,
                IsActive = user.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateUserDto dto)
    {
        User user = new()
        {
            UserName = dto.UserName,
            PasswordHash = dto.Password,
            EmployeeId = dto.EmployeeId,
            IsActive = true
        };

        await _context.Users.AddAsync(user);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        User? user = await _context.Users.FindAsync(id);

        if (user is null)
        {
            return false;
        }

        _context.Users.Remove(user);
        return await _context.SaveChangesAsync() > 0;
    }
}

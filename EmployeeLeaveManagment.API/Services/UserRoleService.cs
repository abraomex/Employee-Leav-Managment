using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class UserRoleService : IUserRoleService
{
    private readonly AppDbContext _context;

    public UserRoleService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserRoleDto>> GetAllAsync()
    {
        return await _context.UserRoles
            .Select(userRole => new UserRoleDto
            {
                UserId = userRole.UserId,
                RoleId = userRole.RoleId
            })
            .ToListAsync();
    }

    public async Task<bool> AssignAsync(CreateUserRoleDto dto)
    {
        bool exists = await _context.UserRoles
            .AnyAsync(userRole => userRole.UserId == dto.UserId && userRole.RoleId == dto.RoleId);

        if (exists)
        {
            return false;
        }

        UserRole userRole = new()
        {
            UserId = dto.UserId,
            RoleId = dto.RoleId
        };

        await _context.UserRoles.AddAsync(userRole);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> RemoveAsync(int userId, int roleId)
    {
        UserRole? userRole = await _context.UserRoles
            .FirstOrDefaultAsync(item => item.UserId == userId && item.RoleId == roleId);

        if (userRole is null)
        {
            return false;
        }

        _context.UserRoles.Remove(userRole);
        return await _context.SaveChangesAsync() > 0;
    }
}

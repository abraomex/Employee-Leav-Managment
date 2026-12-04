using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class RoleService : IRoleService
{
    private readonly AppDbContext _context;

    public RoleService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RoleDto>> GetAllAsync()
    {
        return await _context.Roles
            .Select(role => new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Key = role.Key,
                IsActive = role.IsActive
            })
            .ToListAsync();
    }

    public async Task<RoleDto?> GetByIdAsync(int id)
    {
        return await _context.Roles
            .Where(role => role.Id == id)
            .Select(role => new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Key = role.Key,
                IsActive = role.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateRoleDto dto)
    {
        Role role = new()
        {
            Name = dto.Name,
            Key = dto.Key,
            IsActive = dto.IsActive
        };

        await _context.Roles.AddAsync(role);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(int id, UpdateRoleDto dto)
    {
        Role? role = await _context.Roles.FindAsync(id);

        if (role is null)
        {
            return false;
        }

        role.Name = dto.Name;
        role.Key = dto.Key;
        role.IsActive = dto.IsActive;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Role? role = await _context.Roles.FindAsync(id);

        if (role is null)
        {
            return false;
        }

        _context.Roles.Remove(role);
        return await _context.SaveChangesAsync() > 0;
    }
}

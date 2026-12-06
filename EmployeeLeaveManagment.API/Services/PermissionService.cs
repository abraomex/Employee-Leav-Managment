using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class PermissionService : IPermissionService
{
    private readonly AppDbContext _context;

    public PermissionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PermissionDto>> GetAllAsync()
    {
        return await _context.Permissions
            .Select(permission => new PermissionDto
            {
                Id = permission.Id,
                Code = permission.Code,
                Name = permission.Name
            })
            .ToListAsync();
    }

    public async Task<List<PermissionDto>> GetByRoleIdAsync(int roleId)
    {
        return await _context.RolePermissions
            .Where(rolePermission => rolePermission.RoleId == roleId)
            .Select(rolePermission => new PermissionDto
            {
                Id = rolePermission.Permission.Id,
                Code = rolePermission.Permission.Code,
                Name = rolePermission.Permission.Name
            })
            .ToListAsync();
    }

    public async Task<bool> CreateAsync(CreatePermissionDto dto)
    {
        Permission permission = new()
        {
            Code = dto.Code,
            Name = dto.Name
        };

        await _context.Permissions.AddAsync(permission);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Permission? permission = await _context.Permissions.FindAsync(id);

        if (permission is null)
        {
            return false;
        }

        _context.Permissions.Remove(permission);
        return await _context.SaveChangesAsync() > 0;
    }
}

using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class ClearanceDepartmentService : IClearanceDepartmentService
{
    private readonly AppDbContext _context;

    public ClearanceDepartmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClearanceDepartmentDto>> GetAllAsync()
    {
        return await _context.ClearanceDepartments
            .Select(clearanceDepartment => new ClearanceDepartmentDto
            {
                Id = clearanceDepartment.Id,
                DepartmentId = clearanceDepartment.DepartmentId,
                DepartmentName = clearanceDepartment.Department.Name,
                Items = clearanceDepartment.Items
                    .Select(item => new ClearanceItemDto
                    {
                        Id = item.Id,
                        ClearanceDepartmentId = item.ClearanceDepartmentId,
                        Name = item.Name,
                        IsRequired = item.IsRequired
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<bool> CreateAsync(CreateClearanceDepartmentDto dto)
    {
        if (await _context.ClearanceDepartments.AnyAsync(clearanceDepartment => clearanceDepartment.DepartmentId == dto.DepartmentId))
        {
            return false;
        }

        await _context.ClearanceDepartments.AddAsync(new ClearanceDepartment { DepartmentId = dto.DepartmentId });
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> AddItemAsync(int clearanceDepartmentId, CreateClearanceItemDto dto)
    {
        ClearanceDepartment? clearanceDepartment = await _context.ClearanceDepartments.FindAsync(clearanceDepartmentId);

        if (clearanceDepartment is null)
        {
            return false;
        }

        await _context.ClearanceItems.AddAsync(new ClearanceItem
        {
            ClearanceDepartmentId = clearanceDepartmentId,
            Name = dto.Name,
            IsRequired = dto.IsRequired
        });

        return await _context.SaveChangesAsync() > 0;
    }
}

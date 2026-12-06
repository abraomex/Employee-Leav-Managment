using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class DepartmentService : IDepartmentService
{
    private readonly AppDbContext _context;

    public DepartmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        return await _context.Departments
            .Select(department => new DepartmentDto
            {
                Id = department.Id,
                Code = department.Code,
                Name = department.Name,
                ManagerEmployeeId = department.ManagerEmployeeId,
                ManagerEmployeeName = department.ManagerEmployee != null ? department.ManagerEmployee.FullName : string.Empty,
                EmployeeCount = department.Employees.Count
            })
            .ToListAsync();
    }

    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        return await _context.Departments
            .Where(department => department.Id == id)
            .Select(department => new DepartmentDto
            {
                Id = department.Id,
                Code = department.Code,
                Name = department.Name,
                ManagerEmployeeId = department.ManagerEmployeeId,
                ManagerEmployeeName = department.ManagerEmployee != null ? department.ManagerEmployee.FullName : string.Empty,
                EmployeeCount = department.Employees.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateDepartmentDto dto)
    {
        Department department = new()
        {
            Code = dto.Code,
            Name = dto.Name,
            ManagerEmployeeId = dto.ManagerEmployeeId
        };

        await _context.Departments.AddAsync(department);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(int id, UpdateDepartmentDto dto)
    {
        Department? department = await _context.Departments.FindAsync(id);

        if (department is null)
        {
            return false;
        }

        department.Code = dto.Code;
        department.Name = dto.Name;
        department.ManagerEmployeeId = dto.ManagerEmployeeId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Department? department = await _context.Departments.FindAsync(id);

        if (department is null)
        {
            return false;
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
        return true;
    }
}

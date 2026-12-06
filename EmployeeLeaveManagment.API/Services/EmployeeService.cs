using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeDto>> GetAllAsync()
    {
        return await _context.Employees
            .Select(employee => new EmployeeDto
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FullName = employee.FullName,
                Gender = employee.Gender,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                JobTitle = employee.JobTitle,
                HireDate = employee.HireDate,
                Status = employee.Status,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department.Name
            })
            .ToListAsync();
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        return await _context.Employees
            .Where(employee => employee.Id == id)
            .Select(employee => new EmployeeDto
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FullName = employee.FullName,
                Gender = employee.Gender,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                JobTitle = employee.JobTitle,
                HireDate = employee.HireDate,
                Status = employee.Status,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department.Name
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateEmployeeDto dto)
    {
        Employee employee = new()
        {
            EmployeeCode = dto.EmployeeCode,
            FullName = dto.FullName,
            Gender = dto.Gender,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            JobTitle = dto.JobTitle,
            HireDate = dto.HireDate,
            Status = dto.Status,
            DepartmentId = dto.DepartmentId
        };

        await _context.Employees.AddAsync(employee);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        Employee? employee = await _context.Employees.FindAsync(id);

        if (employee is null)
        {
            return false;
        }

        employee.EmployeeCode = dto.EmployeeCode;
        employee.FullName = dto.FullName;
        employee.Gender = dto.Gender;
        employee.Email = dto.Email;
        employee.PhoneNumber = dto.PhoneNumber;
        employee.JobTitle = dto.JobTitle;
        employee.HireDate = dto.HireDate;
        employee.Status = dto.Status;
        employee.DepartmentId = dto.DepartmentId;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Employee? employee = await _context.Employees.FindAsync(id);

        if (employee is null)
        {
            return false;
        }

        _context.Employees.Remove(employee);
        return await _context.SaveChangesAsync() > 0;
    }
}

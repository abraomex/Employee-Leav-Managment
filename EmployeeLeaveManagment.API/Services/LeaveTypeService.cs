using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class LeaveTypeService : ILeaveTypeService
{
    private readonly AppDbContext _context;

    public LeaveTypeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaveTypeDto>> GetAllAsync()
    {
        return await _context.LeaveTypes
            .Select(leaveType => new LeaveTypeDto
            {
                Id = leaveType.Id,
                Code = leaveType.Code,
                Name = leaveType.Name,
                AnnualQuota = leaveType.AnnualQuota,
                MinimumServiceMonths = leaveType.MinimumServiceMonths,
                ClearanceRequired = leaveType.ClearanceRequired
            })
            .ToListAsync();
    }

    public async Task<LeaveTypeDto?> GetByIdAsync(int id)
    {
        return await _context.LeaveTypes
            .Where(leaveType => leaveType.Id == id)
            .Select(leaveType => new LeaveTypeDto
            {
                Id = leaveType.Id,
                Code = leaveType.Code,
                Name = leaveType.Name,
                AnnualQuota = leaveType.AnnualQuota,
                MinimumServiceMonths = leaveType.MinimumServiceMonths,
                ClearanceRequired = leaveType.ClearanceRequired
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateLeaveTypeDto dto)
    {
        LeaveType leaveType = new()
        {
            Code = dto.Code,
            Name = dto.Name,
            AnnualQuota = dto.AnnualQuota,
            MinimumServiceMonths = dto.MinimumServiceMonths,
            ClearanceRequired = dto.ClearanceRequired
        };

        await _context.LeaveTypes.AddAsync(leaveType);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(int id, UpdateLeaveTypeDto dto)
    {
        LeaveType? leaveType = await _context.LeaveTypes.FindAsync(id);

        if (leaveType is null)
        {
            return false;
        }

        leaveType.Code = dto.Code;
        leaveType.Name = dto.Name;
        leaveType.AnnualQuota = dto.AnnualQuota;
        leaveType.MinimumServiceMonths = dto.MinimumServiceMonths;
        leaveType.ClearanceRequired = dto.ClearanceRequired;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        LeaveType? leaveType = await _context.LeaveTypes.FindAsync(id);

        if (leaveType is null)
        {
            return false;
        }

        _context.LeaveTypes.Remove(leaveType);
        return await _context.SaveChangesAsync() > 0;
    }
}

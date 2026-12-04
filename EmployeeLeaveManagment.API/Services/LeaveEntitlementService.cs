using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class LeaveEntitlementService : ILeaveEntitlementService
{
    private readonly AppDbContext _context;

    public LeaveEntitlementService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaveEntitlementDto>> GetAllAsync()
    {
        return await _context.LeaveEntitlements
            .Select(entitlement => new LeaveEntitlementDto
            {
                Id = entitlement.Id,
                EmployeeId = entitlement.EmployeeId,
                EmployeeName = entitlement.Employee.FullName,
                LeaveTypeId = entitlement.LeaveTypeId,
                LeaveTypeName = entitlement.LeaveType.Name,
                Year = entitlement.Year,
                BaseDays = entitlement.BaseDays,
                CarryDays = entitlement.CarryDays,
                BonusDays = entitlement.BonusDays,
                TotalDays = entitlement.TotalDays,
                UsedDays = entitlement.UsedDays
            })
            .ToListAsync();
    }

    public async Task<LeaveEntitlementDto?> GetByIdAsync(int id)
    {
        return await _context.LeaveEntitlements
            .Where(entitlement => entitlement.Id == id)
            .Select(entitlement => new LeaveEntitlementDto
            {
                Id = entitlement.Id,
                EmployeeId = entitlement.EmployeeId,
                EmployeeName = entitlement.Employee.FullName,
                LeaveTypeId = entitlement.LeaveTypeId,
                LeaveTypeName = entitlement.LeaveType.Name,
                Year = entitlement.Year,
                BaseDays = entitlement.BaseDays,
                CarryDays = entitlement.CarryDays,
                BonusDays = entitlement.BonusDays,
                TotalDays = entitlement.TotalDays,
                UsedDays = entitlement.UsedDays
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateLeaveEntitlementDto dto)
    {
        LeaveEntitlement entitlement = new()
        {
            EmployeeId = dto.EmployeeId,
            LeaveTypeId = dto.LeaveTypeId,
            Year = dto.Year,
            BaseDays = dto.BaseDays,
            CarryDays = dto.CarryDays,
            BonusDays = dto.BonusDays,
            TotalDays = dto.BaseDays + dto.CarryDays + dto.BonusDays,
            UsedDays = 0
        };

        await _context.LeaveEntitlements.AddAsync(entitlement);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(int id, CreateLeaveEntitlementDto dto)
    {
        LeaveEntitlement? entitlement = await _context.LeaveEntitlements.FindAsync(id);

        if (entitlement is null)
        {
            return false;
        }

        entitlement.EmployeeId = dto.EmployeeId;
        entitlement.LeaveTypeId = dto.LeaveTypeId;
        entitlement.Year = dto.Year;
        entitlement.BaseDays = dto.BaseDays;
        entitlement.CarryDays = dto.CarryDays;
        entitlement.BonusDays = dto.BonusDays;
        entitlement.TotalDays = dto.BaseDays + dto.CarryDays + dto.BonusDays;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        LeaveEntitlement? entitlement = await _context.LeaveEntitlements.FindAsync(id);

        if (entitlement is null)
        {
            return false;
        }

        _context.LeaveEntitlements.Remove(entitlement);
        return await _context.SaveChangesAsync() > 0;
    }
}

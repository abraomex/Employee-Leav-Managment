using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class LeaveBalanceService : ILeaveBalanceService
{
    private readonly AppDbContext _context;

    public LeaveBalanceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaveBalanceDto>> GetAllAsync()
    {
        return await _context.LeaveBalances
            .Select(balance => new LeaveBalanceDto
            {
                Id = balance.Id,
                EmployeeId = balance.EmployeeId,
                EmployeeName = balance.Employee.FullName,
                LeaveTypeId = balance.LeaveTypeId,
                LeaveTypeName = balance.LeaveType.Name,
                Year = balance.Year,
                BaseDays = balance.BaseDays,
                CarryDays = balance.CarryDays,
                BonusDays = balance.BonusDays,
                TotalDays = balance.TotalDays,
                UsedDays = balance.UsedDays,
                RemainingDays = balance.RemainingDays
            })
            .ToListAsync();
    }

    public async Task<LeaveBalanceDto?> GetByIdAsync(int id)
    {
        return await _context.LeaveBalances
            .Where(balance => balance.Id == id)
            .Select(balance => new LeaveBalanceDto
            {
                Id = balance.Id,
                EmployeeId = balance.EmployeeId,
                EmployeeName = balance.Employee.FullName,
                LeaveTypeId = balance.LeaveTypeId,
                LeaveTypeName = balance.LeaveType.Name,
                Year = balance.Year,
                BaseDays = balance.BaseDays,
                CarryDays = balance.CarryDays,
                BonusDays = balance.BonusDays,
                TotalDays = balance.TotalDays,
                UsedDays = balance.UsedDays,
                RemainingDays = balance.RemainingDays
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<LeaveBalanceDto>> GetByEmployeeIdAsync(int employeeId)
    {
        return await _context.LeaveBalances
            .Where(balance => balance.EmployeeId == employeeId)
            .Select(balance => new LeaveBalanceDto
            {
                Id = balance.Id,
                EmployeeId = balance.EmployeeId,
                EmployeeName = balance.Employee.FullName,
                LeaveTypeId = balance.LeaveTypeId,
                LeaveTypeName = balance.LeaveType.Name,
                Year = balance.Year,
                BaseDays = balance.BaseDays,
                CarryDays = balance.CarryDays,
                BonusDays = balance.BonusDays,
                TotalDays = balance.TotalDays,
                UsedDays = balance.UsedDays,
                RemainingDays = balance.RemainingDays
            })
            .ToListAsync();
    }
}

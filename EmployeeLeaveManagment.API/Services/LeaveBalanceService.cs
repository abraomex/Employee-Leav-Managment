using System.Linq.Expressions;
using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class LeaveBalanceService : ILeaveBalanceService
{
    private static readonly Expression<Func<LeaveBalance, LeaveBalanceDto>> ToDto = balance => new LeaveBalanceDto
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
    };

    private readonly AppDbContext _context;

    public LeaveBalanceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaveBalanceDto>> GetAllAsync()
    {
        return await _context.LeaveBalances.Select(ToDto).ToListAsync();
    }

    public async Task<LeaveBalanceDto?> GetByIdAsync(int id)
    {
        return await _context.LeaveBalances
            .Where(balance => balance.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync();
    }

    public async Task<List<LeaveBalanceDto>> GetByEmployeeIdAsync(int employeeId)
    {
        return await _context.LeaveBalances
            .Where(balance => balance.EmployeeId == employeeId)
            .Select(ToDto)
            .ToListAsync();
    }

    public async Task<int> GenerateCurrentYearAsync()
    {
        int year = DateTime.UtcNow.Year;
        List<int> employeeIds = await _context.Employees
            .Where(employee => employee.Status == "Active")
            .Select(employee => employee.Id)
            .ToListAsync();
        List<LeaveType> leaveTypes = await _context.LeaveTypes.ToListAsync();
        var existingPairs = await _context.LeaveBalances
            .Where(balance => balance.Year == year)
            .Select(balance => new { balance.EmployeeId, balance.LeaveTypeId })
            .ToListAsync();
        HashSet<(int EmployeeId, int LeaveTypeId)> existing = existingPairs
            .Select(pair => (pair.EmployeeId, pair.LeaveTypeId))
            .ToHashSet();
        List<LeaveBalance> newBalances = new();

        foreach (int employeeId in employeeIds)
        {
            foreach (LeaveType leaveType in leaveTypes)
            {
                if (!existing.Add((employeeId, leaveType.Id)))
                {
                    continue;
                }

                newBalances.Add(new LeaveBalance
                {
                    EmployeeId = employeeId,
                    LeaveTypeId = leaveType.Id,
                    Year = year,
                    BaseDays = leaveType.AnnualQuota,
                    TotalDays = leaveType.AnnualQuota,
                    RemainingDays = leaveType.AnnualQuota
                });
            }
        }

        if (newBalances.Count == 0)
        {
            return 0;
        }

        _context.LeaveBalances.AddRange(newBalances);
        await _context.SaveChangesAsync();
        return newBalances.Count;
    }
}

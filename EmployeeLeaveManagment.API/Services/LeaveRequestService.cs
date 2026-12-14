using System.Linq.Expressions;
using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Contracts;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private static readonly Expression<Func<LeaveRequest, LeaveRequestDto>> ToDto = request => new LeaveRequestDto
    {
        Id = request.Id,
        RequestNumber = request.RequestNumber,
        EmployeeId = request.EmployeeId,
        EmployeeName = request.Employee.FullName,
        LeaveTypeId = request.LeaveTypeId,
        LeaveTypeName = request.LeaveType.Name,
        StartDate = request.StartDate,
        EndDate = request.EndDate,
        Days = request.Days,
        Status = request.Status,
        Reason = request.Reason
    };

    private readonly AppDbContext _context;

    public LeaveRequestService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaveRequestDto>> GetAllAsync()
    {
        return await _context.LeaveRequests.Select(ToDto).ToListAsync();
    }

    public async Task<LeaveRequestDto?> GetByIdAsync(int id)
    {
        return await _context.LeaveRequests
            .Where(request => request.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateLeaveRequestDto dto)
    {
        LeaveType? leaveType = await _context.LeaveTypes.FindAsync(dto.LeaveTypeId);

        if (leaveType is null)
        {
            return false;
        }

        int days = (dto.EndDate.Date - dto.StartDate.Date).Days + 1;
        Role? departmentManagerRole = await _context.Roles.FirstOrDefaultAsync(role => role.Key == "DEPT_MANAGER");
        Role? hrManagerRole = await _context.Roles.FirstOrDefaultAsync(role => role.Key == "HR_MANAGER");

        if (departmentManagerRole is null || hrManagerRole is null)
        {
            throw new InvalidOperationException("The required approval roles have not been seeded.");
        }

        int? departmentManagerId = await _context.UserRoles
            .Where(userRole => userRole.RoleId == departmentManagerRole.Id)
            .Select(userRole => (int?)userRole.UserId)
            .FirstOrDefaultAsync();
        int? hrManagerId = await _context.UserRoles
            .Where(userRole => userRole.RoleId == hrManagerRole.Id)
            .Select(userRole => (int?)userRole.UserId)
            .FirstOrDefaultAsync();

        LeaveRequest request = new()
        {
            RequestNumber = $"LR{DateTime.Now:yyyyMMddHHmmssfff}",
            EmployeeId = dto.EmployeeId,
            LeaveTypeId = dto.LeaveTypeId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Days = days,
            Status = LeaveRequestStatus.Submitted,
            Reason = dto.Reason,
            SubmittedAt = DateTime.UtcNow
        };

        await _context.LeaveRequests.AddAsync(request);
        await _context.SaveChangesAsync();

        _context.Approvals.AddRange(
            new Approval
            {
                LeaveRequestId = request.Id,
                StepNumber = 1,
                StepName = "Department Manager",
                ApproverId = departmentManagerId,
                Status = ApprovalStatus.Pending
            },
            new Approval
            {
                LeaveRequestId = request.Id,
                StepNumber = 2,
                StepName = "HR Manager",
                ApproverId = hrManagerId,
                Status = ApprovalStatus.Pending
            });

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateLeaveRequestDto dto)
    {
        LeaveRequest? request = await _context.LeaveRequests.FindAsync(id);

        if (request is null)
        {
            return false;
        }

        request.EmployeeId = dto.EmployeeId;
        request.LeaveTypeId = dto.LeaveTypeId;
        request.StartDate = dto.StartDate;
        request.EndDate = dto.EndDate;
        request.Days = (dto.EndDate.Date - dto.StartDate.Date).Days + 1;
        request.Status = dto.Status;
        request.Reason = dto.Reason;
        request.UpdatedAt = DateTime.UtcNow;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        LeaveRequest? request = await _context.LeaveRequests.FindAsync(id);

        if (request is null)
        {
            return false;
        }

        _context.LeaveRequests.Remove(request);
        return await _context.SaveChangesAsync() > 0;
    }
}

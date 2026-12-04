using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private readonly AppDbContext _context;

    public LeaveRequestService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaveRequestDto>> GetAllAsync()
    {
        return await _context.LeaveRequests
            .Select(request => new LeaveRequestDto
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
                Status = request.Status
            })
            .ToListAsync();
    }

    public async Task<LeaveRequestDto?> GetByIdAsync(int id)
    {
        return await _context.LeaveRequests
            .Where(request => request.Id == id)
            .Select(request => new LeaveRequestDto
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
                Status = request.Status
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateLeaveRequestDto dto)
    {
        int days = (dto.EndDate.Date - dto.StartDate.Date).Days + 1;

        LeaveRequest request = new()
        {
            RequestNumber = $"LR{DateTime.Now:yyyyMMddHHmmss}",
            EmployeeId = dto.EmployeeId,
            LeaveTypeId = dto.LeaveTypeId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Days = days,
            Status = "Submitted"
        };

        await _context.LeaveRequests.AddAsync(request);
        return await _context.SaveChangesAsync() > 0;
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

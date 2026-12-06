using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class ClearanceService : IClearanceService
{
    private readonly AppDbContext _context;

    public ClearanceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClearanceDto>> GetAllAsync()
    {
        return await _context.Clearances
            .Select(clearance => new ClearanceDto
            {
                Id = clearance.Id,
                ClearanceNumber = clearance.ClearanceNumber,
                EmployeeName = clearance.LeaveRequest.Employee.FullName,
                LeaveRequestId = clearance.LeaveRequestId,
                ClearanceDepartmentId = clearance.ClearanceDepartmentId,
                ClearanceDepartmentName = clearance.ClearanceDepartment.Department.Name,
                Status = clearance.Status,
                Comments = clearance.Comments,
                CompletedAt = clearance.CompletedAt,
                CompletedByUserId = clearance.CompletedByUserId
            })
            .ToListAsync();
    }

    public async Task<ClearanceDto?> GetByIdAsync(int id)
    {
        return await _context.Clearances
            .Where(clearance => clearance.Id == id)
            .Select(clearance => new ClearanceDto
            {
                Id = clearance.Id,
                ClearanceNumber = clearance.ClearanceNumber,
                EmployeeName = clearance.LeaveRequest.Employee.FullName,
                LeaveRequestId = clearance.LeaveRequestId,
                ClearanceDepartmentId = clearance.ClearanceDepartmentId,
                ClearanceDepartmentName = clearance.ClearanceDepartment.Department.Name,
                Status = clearance.Status,
                Comments = clearance.Comments,
                CompletedAt = clearance.CompletedAt,
                CompletedByUserId = clearance.CompletedByUserId
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateClearanceDto dto)
    {
        Clearance clearance = new()
        {
            ClearanceNumber = $"CLR{DateTime.Now:yyyyMMddHHmmss}",
            LeaveRequestId = dto.LeaveRequestId,
            ClearanceDepartmentId = dto.ClearanceDepartmentId,
            Status = "Pending Clearance",
            Comments = string.Empty
        };

        await _context.Clearances.AddAsync(clearance);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(int id, UpdateClearanceDto dto)
    {
        Clearance? clearance = await _context.Clearances.FindAsync(id);

        if (clearance is null)
        {
            return false;
        }

        clearance.Status = dto.Status;
        clearance.Comments = dto.Comments;

        if (dto.CompletedByUserId.HasValue && dto.CompletedByUserId.Value > 0)
        {
            clearance.CompletedByUserId = dto.CompletedByUserId;
        }

        if (string.Equals(dto.Status, "Completed", StringComparison.OrdinalIgnoreCase))
        {
            clearance.CompletedAt ??= DateTime.UtcNow;
        }
        else
        {
            clearance.CompletedAt = null;
            clearance.CompletedByUserId = null;
        }

        await _context.SaveChangesAsync();

        LeaveRequest? request = await _context.LeaveRequests
            .Include(item => item.Clearances)
            .FirstOrDefaultAsync(item => item.Id == clearance.LeaveRequestId);

        if (request is null)
        {
            return true;
        }

        bool allCompleted = request.Clearances.Count > 0
            && request.Clearances.All(item => string.Equals(item.Status, "Completed", StringComparison.OrdinalIgnoreCase));

        if (allCompleted)
        {
            request.Status = "Completed";
            request.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Clearance? clearance = await _context.Clearances.FindAsync(id);

        if (clearance is null)
        {
            return false;
        }

        _context.Clearances.Remove(clearance);
        return await _context.SaveChangesAsync() > 0;
    }
}

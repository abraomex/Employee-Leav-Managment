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
        return await _context.Set<Clearance>()
            .Select(clearance => new ClearanceDto
            {
                Id = clearance.Id,
                ClearanceNumber = clearance.ClearanceNumber,
                EmployeeId = clearance.EmployeeId,
                EmployeeName = clearance.Employee.FullName,
                LeaveRequestId = clearance.LeaveRequestId,
                ClearanceDepartmentId = clearance.ClearanceDepartmentId,
                ClearanceDepartmentName = clearance.ClearanceDepartment.Name,
                Status = clearance.Status,
                Comments = clearance.Comments,
                CompletedAt = clearance.CompletedAt
            })
            .ToListAsync();
    }

    public async Task<ClearanceDto?> GetByIdAsync(int id)
    {
        return await _context.Set<Clearance>()
            .Where(clearance => clearance.Id == id)
            .Select(clearance => new ClearanceDto
            {
                Id = clearance.Id,
                ClearanceNumber = clearance.ClearanceNumber,
                EmployeeId = clearance.EmployeeId,
                EmployeeName = clearance.Employee.FullName,
                LeaveRequestId = clearance.LeaveRequestId,
                ClearanceDepartmentId = clearance.ClearanceDepartmentId,
                ClearanceDepartmentName = clearance.ClearanceDepartment.Name,
                Status = clearance.Status,
                Comments = clearance.Comments,
                CompletedAt = clearance.CompletedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateClearanceDto dto)
    {
        var request = await _context.LeaveRequests
            .Where(item => item.Id == dto.LeaveRequestId)
            .Select(item => new { item.EmployeeId, item.Status })
            .FirstOrDefaultAsync();

        bool departmentExists = await _context.Set<ClearanceDepartment>()
            .AnyAsync(department => department.Id == dto.ClearanceDepartmentId);

        bool clearanceExists = await _context.Set<Clearance>()
            .AnyAsync(clearance => clearance.LeaveRequestId == dto.LeaveRequestId
                && clearance.ClearanceDepartmentId == dto.ClearanceDepartmentId);

        if (request is null || request.Status != "Pending Clearance"
            || request.EmployeeId != dto.EmployeeId || !departmentExists || clearanceExists)
        {
            return false;
        }

        Clearance clearance = new()
        {
            ClearanceNumber = $"CL{dto.LeaveRequestId:000000}{dto.ClearanceDepartmentId:000}",
            EmployeeId = dto.EmployeeId,
            LeaveRequestId = dto.LeaveRequestId,
            ClearanceDepartmentId = dto.ClearanceDepartmentId,
            Status = "Pending",
            Comments = string.Empty
        };

        await _context.Set<Clearance>().AddAsync(clearance);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> CreateForLeaveRequestAsync(int leaveRequestId)
    {
        LeaveRequest? request = await _context.LeaveRequests.FindAsync(leaveRequestId);

        if (request is null || request.Status != "Pending Clearance")
        {
            return false;
        }

        List<ClearanceDepartment> departments = await _context.Set<ClearanceDepartment>()
            .OrderBy(department => department.Id)
            .ToListAsync();

        if (departments.Count == 0)
        {
            return false;
        }

        List<int> existingDepartmentIds = await _context.Set<Clearance>()
            .Where(clearance => clearance.LeaveRequestId == leaveRequestId)
            .Select(clearance => clearance.ClearanceDepartmentId)
            .ToListAsync();

        foreach (ClearanceDepartment department in departments)
        {
            if (existingDepartmentIds.Contains(department.Id))
            {
                continue;
            }

            await _context.Set<Clearance>().AddAsync(new Clearance
            {
                ClearanceNumber = $"CL{leaveRequestId:000000}{department.Id:000}",
                EmployeeId = request.EmployeeId,
                LeaveRequestId = leaveRequestId,
                ClearanceDepartmentId = department.Id,
                Status = "Pending",
                Comments = string.Empty
            });
        }

        return await _context.SaveChangesAsync() > 0 || existingDepartmentIds.Count == departments.Count;
    }

    public async Task<bool> UpdateAsync(int id, UpdateClearanceDto dto)
    {
        Clearance? clearance = await _context.Set<Clearance>().FindAsync(id);

        if (clearance is null || dto.Status != "Completed" && dto.Status != "Rejected")
        {
            return false;
        }

        LeaveRequest? request = await _context.LeaveRequests.FindAsync(clearance.LeaveRequestId);

        if (request is null)
        {
            return false;
        }

        clearance.Status = dto.Status;
        clearance.Comments = dto.Comments;
        clearance.CompletedAt = dto.Status == "Completed" ? DateTime.Now : null;

        if (dto.Status == "Rejected")
        {
            request.Status = "Rejected";
        }
        else
        {
            bool pendingClearance = await _context.Set<Clearance>()
                .AnyAsync(item => item.LeaveRequestId == clearance.LeaveRequestId
                    && item.Id != clearance.Id
                    && item.Status != "Completed");

            if (!pendingClearance)
            {
                request.Status = "Completed";
            }
        }

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Clearance? clearance = await _context.Set<Clearance>().FindAsync(id);

        if (clearance is null)
        {
            return false;
        }

        _context.Set<Clearance>().Remove(clearance);
        return await _context.SaveChangesAsync() > 0;
    }
}

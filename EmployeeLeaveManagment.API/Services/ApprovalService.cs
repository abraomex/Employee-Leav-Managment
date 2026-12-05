using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class ApprovalService : IApprovalService
{
    private readonly AppDbContext _context;
    private readonly IClearanceService _clearanceService;

    public ApprovalService(AppDbContext context, IClearanceService clearanceService)
    {
        _context = context;
        _clearanceService = clearanceService;
    }

    public async Task<List<ApprovalDto>> GetAllAsync()
    {
        return await _context.Approvals
            .Select(approval => new ApprovalDto
            {
                Id = approval.Id,
                LeaveRequestId = approval.LeaveRequestId,
                ApproverId = approval.ApproverId,
                ApprovalStepId = approval.ApprovalStepId,
                Status = approval.Status,
                Comments = approval.Comments,
                ApprovedAt = approval.ApprovedAt
            })
            .ToListAsync();
    }

    public async Task<ApprovalDto?> GetByIdAsync(int id)
    {
        return await _context.Approvals
            .Where(approval => approval.Id == id)
            .Select(approval => new ApprovalDto
            {
                Id = approval.Id,
                LeaveRequestId = approval.LeaveRequestId,
                ApproverId = approval.ApproverId,
                ApprovalStepId = approval.ApprovalStepId,
                Status = approval.Status,
                Comments = approval.Comments,
                ApprovedAt = approval.ApprovedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateApprovalDto dto)
    {
        Approval approval = new()
        {
            LeaveRequestId = dto.LeaveRequestId,
            ApproverId = dto.ApproverId,
            ApprovalStepId = dto.ApprovalStepId,
            Status = "Pending",
            Comments = string.Empty
        };

        await _context.Approvals.AddAsync(approval);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(int id, UpdateApprovalDto dto)
    {
        Approval? approval = await _context.Approvals
            .Include(item => item.ApprovalStep)
            .ThenInclude(step => step.ApprovalWorkflow)
            .ThenInclude(workflow => workflow.Steps)
            .Include(item => item.LeaveRequest)
            .ThenInclude(request => request.LeaveType)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (approval is null)
        {
            return false;
        }

        if (approval.Status != "Pending")
        {
            return false;
        }

        if (dto.Status != "Approved" && dto.Status != "Rejected")
        {
            return false;
        }

        approval.Status = dto.Status;
        approval.Comments = dto.Comments;
        approval.ApprovedAt = DateTime.Now;

        if (dto.Status == "Rejected")
        {
            approval.LeaveRequest.Status = "Rejected";
            return await _context.SaveChangesAsync() > 0;
        }

        ApprovalWorkflow workflow = approval.ApprovalStep.ApprovalWorkflow;

        if (workflow.IsParallel)
        {
            bool otherApprovalsPending = await _context.Approvals
                .AnyAsync(item => item.LeaveRequestId == approval.LeaveRequestId
                    && item.Id != approval.Id
                    && item.Status != "Approved");

            if (!otherApprovalsPending)
            {
                if (!await CompleteRequestAsync(approval))
                {
                    return false;
                }
            }
        }
        else
        {
            ApprovalStep? nextStep = workflow.Steps
                .Where(step => step.StepNumber > approval.ApprovalStep.StepNumber)
                .OrderBy(step => step.StepNumber)
                .FirstOrDefault();

            if (nextStep is null)
            {
                if (!await CompleteRequestAsync(approval))
                {
                    return false;
                }
            }
            else
            {
                int approverId = await _context.Users
                    .Where(user => user.IsActive && user.UserRoles.Any(userRole =>
                        userRole.RoleId == nextStep.RoleId && userRole.Role.IsActive))
                    .Select(user => user.Id)
                    .FirstOrDefaultAsync();

                if (approverId == 0)
                {
                    return false;
                }

                await _context.Approvals.AddAsync(new Approval
                {
                    LeaveRequestId = approval.LeaveRequestId,
                    ApproverId = approverId,
                    ApprovalStepId = nextStep.Id,
                    Status = "Pending",
                    Comments = string.Empty
                });
            }
        }

        return await _context.SaveChangesAsync() > 0;
    }

    private async Task<bool> CompleteRequestAsync(Approval approval)
    {
        if (!approval.LeaveRequest.LeaveType.ClearanceRequired)
        {
            approval.LeaveRequest.Status = "Approved";
            return true;
        }

        approval.LeaveRequest.Status = "Pending Clearance";
        return await _clearanceService.CreateForLeaveRequestAsync(approval.LeaveRequestId);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Approval? approval = await _context.Approvals.FindAsync(id);

        if (approval is null)
        {
            return false;
        }

        _context.Approvals.Remove(approval);
        return await _context.SaveChangesAsync() > 0;
    }
}

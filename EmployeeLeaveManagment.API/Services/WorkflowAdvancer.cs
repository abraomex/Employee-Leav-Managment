using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeLeaveManagment.Contracts;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

internal static class WorkflowAdvancer
{
    public static async Task AdvanceAsync(AppDbContext context, LeaveRequest request, LeaveType leaveType)
    {
        if (leaveType.ClearanceRequired)
        {
            List<ClearanceDepartment> departments = await context.ClearanceDepartments
                .Include(department => department.Department)
                .Include(department => department.Items)
                .ToListAsync();

            if (departments.Count > 0)
            {
                HashSet<int> existingDepartmentIds = (await context.Clearances
                    .Where(clearance => clearance.LeaveRequestId == request.Id)
                    .Select(clearance => clearance.ClearanceDepartmentId)
                    .ToListAsync())
                    .ToHashSet();

                foreach (ClearanceDepartment department in departments)
                {
                    if (existingDepartmentIds.Contains(department.Id))
                    {
                        continue;
                    }

                    Clearance clearance = new()
                    {
                        ClearanceNumber = $"CLR-{request.RequestNumber}-{department.Department.Code}",
                        LeaveRequestId = request.Id,
                        ClearanceDepartmentId = department.Id,
                        Status = ClearanceStatus.Pending
                    };

                    context.Clearances.Add(clearance);
                    await context.SaveChangesAsync();

                    foreach (ClearanceItem item in department.Items.Where(item => item.IsRequired))
                    {
                        context.ClearanceItemStatuses.Add(new ClearanceItemStatus
                        {
                            ClearanceId = clearance.Id,
                            ClearanceItemId = item.Id,
                            IsCleared = false
                        });
                    }

                    await context.SaveChangesAsync();
                }

                request.Status = LeaveRequestStatus.PendingClearance;
                request.UpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
                return;
            }
        }

        request.Status = LeaveRequestStatus.Completed;
        request.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
    }
}

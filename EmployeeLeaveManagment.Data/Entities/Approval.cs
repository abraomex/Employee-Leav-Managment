using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.Data.Entities;

public class Approval
{
    public int Id { get; set; }
    public int LeaveRequestId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public LeaveRequest LeaveRequest { get; set; } = null!;
    public int ApproverId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public User Approver { get; set; } = null!;
    public int ApprovalStepId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public ApprovalStep ApprovalStep { get; set; } = null!;
    public string Status { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public DateTime? ApprovedAt { get; set; }
}

namespace EmployeeLeaveManagment.Data.Entities;

public class Approval
{
    public int Id { get; set; }
    public int LeaveRequestId { get; set; }
    public LeaveRequest LeaveRequest { get; set; } = null!;
    public int ApproverId { get; set; }
    public User Approver { get; set; } = null!;
    public int ApprovalStepId { get; set; }
    public ApprovalStep ApprovalStep { get; set; } = null!;
    public string Status { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public DateTime? ApprovedAt { get; set; }
}

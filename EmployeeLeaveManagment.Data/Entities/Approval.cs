namespace EmployeeLeaveManagment.Data.Entities;

public class Approval
{
    public int Id { get; set; }
    public int LeaveRequestId { get; set; }
    public LeaveRequest LeaveRequest { get; set; } = null!;
    public int StepNumber { get; set; }
    public string StepName { get; set; } = string.Empty;
    public int? ApproverId { get; set; }
    public User? Approver { get; set; }
    public string Status { get; set; } = "Pending";
    public string Comments { get; set; } = string.Empty;
    public DateTime? ApprovedAt { get; set; }
}

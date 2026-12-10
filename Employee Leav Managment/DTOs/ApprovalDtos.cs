namespace EmployeeLeaveManagment.Desktop.DTOs;

public class ApprovalDto
{
    public int Id { get; set; }
    public int LeaveRequestId { get; set; }
    public int? ApproverId { get; set; }
    public string ApproverName { get; set; } = string.Empty;
    public int ApprovalStepId { get; set; }
    public int StepNumber { get; set; }
    public string StepName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public DateTime? ApprovedAt { get; set; }
}

public class UpdateApprovalDto
{
    public string Status { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public int? ApproverId { get; set; }
}

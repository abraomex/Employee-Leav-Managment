using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagment.API.DTOs;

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

public class CreateApprovalDto
{
    [Range(1, int.MaxValue)]
    public int LeaveRequestId { get; set; }

    [Range(1, int.MaxValue)]
    public int ApproverId { get; set; }

    [Range(1, int.MaxValue)]
    public int ApprovalStepId { get; set; }
}

public class UpdateApprovalDto
{
    [Required, StringLength(30)]
    public string Status { get; set; } = string.Empty;

    [StringLength(500)]
    public string Comments { get; set; } = string.Empty;

    public int? ApproverId { get; set; }
}

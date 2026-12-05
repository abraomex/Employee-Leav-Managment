using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagment.API.DTOs;

public class ApprovalWorkflowDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public List<ApprovalStepDto> Steps { get; set; } = new();
}

public class CreateApprovalWorkflowDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int RoleId { get; set; }
}

public class UpdateApprovalWorkflowDto : CreateApprovalWorkflowDto
{
}

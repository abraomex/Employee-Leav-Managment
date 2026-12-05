using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagment.API.DTOs;

public class ApprovalWorkflowDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsParallel { get; set; }
    public List<ApprovalStepDto> Steps { get; set; } = new List<ApprovalStepDto>();
}

public class ApprovalStepDto
{
    public int Id { get; set; }
    public int StepNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
}

public class CreateApprovalWorkflowDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public bool IsParallel { get; set; }
}

public class CreateApprovalStepDto
{
    [Range(1, int.MaxValue)]
    public int ApprovalWorkflowId { get; set; }

    [Range(1, int.MaxValue)]
    public int StepNumber { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int RoleId { get; set; }
}

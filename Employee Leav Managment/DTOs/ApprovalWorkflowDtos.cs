namespace EmployeeLeaveManagment.Desktop.DTOs;

public class ApprovalWorkflowDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public List<ApprovalStepDto> Steps { get; set; } = new();
}

public class ApprovalStepDto
{
    public int Id { get; set; }
    public int ApprovalWorkflowId { get; set; }
    public int StepNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
}

public class CreateApprovalWorkflowDto
{
    public string Name { get; set; } = string.Empty;
    public int? LeaveTypeId { get; set; }
}

public class UpdateApprovalWorkflowDto : CreateApprovalWorkflowDto
{
}

public class CreateApprovalStepDto
{
    public int ApprovalWorkflowId { get; set; }
    public int StepNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RoleId { get; set; }
}

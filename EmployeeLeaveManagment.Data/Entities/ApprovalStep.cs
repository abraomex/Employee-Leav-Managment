namespace EmployeeLeaveManagment.Data.Entities;

public class ApprovalStep
{
    public int Id { get; set; }
    public int ApprovalWorkflowId { get; set; }
    public ApprovalWorkflow ApprovalWorkflow { get; set; } = null!;
    public int StepNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
}

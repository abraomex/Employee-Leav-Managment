namespace EmployeeLeaveManagment.Data.Entities;

public class ApprovalWorkflow
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public ICollection<ApprovalStep> Steps { get; set; } = new List<ApprovalStep>();
}

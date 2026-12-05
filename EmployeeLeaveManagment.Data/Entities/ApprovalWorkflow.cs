namespace EmployeeLeaveManagment.Data.Entities;

public class ApprovalWorkflow
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsParallel { get; set; }
    public ICollection<ApprovalStep> Steps { get; set; } = new List<ApprovalStep>();
}

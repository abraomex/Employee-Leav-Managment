namespace EmployeeLeaveManagment.Data.Entities;

public class ApprovalWorkflow
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? LeaveTypeId { get; set; }
    public LeaveType? LeaveType { get; set; }
    public ICollection<ApprovalStep> Steps { get; set; } = new List<ApprovalStep>();
}

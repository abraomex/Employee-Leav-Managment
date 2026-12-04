namespace EmployeeLeaveManagment.Data.Entities;

public class LeaveRequest
{
    public int Id { get; set; }
    public string RequestNumber { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public int LeaveTypeId { get; set; }
    public LeaveType LeaveType { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Days { get; set; }
    public string Status { get; set; } = string.Empty;
    public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
    public ICollection<Clearance> Clearances { get; set; } = new List<Clearance>();
}

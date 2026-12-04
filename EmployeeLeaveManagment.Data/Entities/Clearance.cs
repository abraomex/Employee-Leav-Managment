namespace EmployeeLeaveManagment.Data.Entities;

public class Clearance
{
    public int Id { get; set; }
    public string ClearanceNumber { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public int LeaveRequestId { get; set; }
    public LeaveRequest LeaveRequest { get; set; } = null!;
    public int ClearanceDepartmentId { get; set; }
    public ClearanceDepartment ClearanceDepartment { get; set; } = null!;
    public string Status { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public DateTime? CompletedAt { get; set; }
}

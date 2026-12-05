namespace EmployeeLeaveManagment.Desktop.DTOs;

public class LeaveEntitlementDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public int Year { get; set; }
    public int BaseDays { get; set; }
    public int CarryDays { get; set; }
    public int BonusDays { get; set; }
    public int TotalDays { get; set; }
    public int UsedDays { get; set; }
}

public class CreateLeaveEntitlementDto
{
    public int EmployeeId { get; set; }
    public int LeaveTypeId { get; set; }
    public int Year { get; set; }
    public int BaseDays { get; set; }
    public int CarryDays { get; set; }
    public int BonusDays { get; set; }
}

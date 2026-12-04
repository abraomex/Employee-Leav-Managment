namespace EmployeeLeaveManagment.Data.Entities;

public class LeaveType
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int AnnualQuota { get; set; }
    public int MinimumServiceMonths { get; set; }
    public bool ClearanceRequired { get; set; }
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    public ICollection<LeaveEntitlement> LeaveEntitlements { get; set; } = new List<LeaveEntitlement>();
}

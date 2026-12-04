using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagment.Data.DTOs;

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
    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }

    [Range(1, int.MaxValue)]
    public int LeaveTypeId { get; set; }

    [Range(2000, 2100)]
    public int Year { get; set; }

    [Range(0, 365)]
    public int BaseDays { get; set; }

    [Range(0, 365)]
    public int CarryDays { get; set; }

    [Range(0, 365)]
    public int BonusDays { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagment.Data.DTOs;

public class LeaveTypeDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int AnnualQuota { get; set; }
    public int MinimumServiceMonths { get; set; }
    public bool ClearanceRequired { get; set; }
}

public class CreateLeaveTypeDto
{
    [Required, StringLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 365)]
    public int AnnualQuota { get; set; }

    [Range(0, 600)]
    public int MinimumServiceMonths { get; set; }

    public bool ClearanceRequired { get; set; }
}

public class UpdateLeaveTypeDto : CreateLeaveTypeDto
{
}

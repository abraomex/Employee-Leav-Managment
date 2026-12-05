namespace EmployeeLeaveManagment.Desktop.DTOs;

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
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int AnnualQuota { get; set; }
    public int MinimumServiceMonths { get; set; }
    public bool ClearanceRequired { get; set; }
}

public class UpdateLeaveTypeDto : CreateLeaveTypeDto
{
}

namespace EmployeeLeaveManagment.Desktop.DTOs;

public class ClearanceDto
{
    public int Id { get; set; }
    public string ClearanceNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public int LeaveRequestId { get; set; }
    public int ClearanceDepartmentId { get; set; }
    public string ClearanceDepartmentName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public DateTime? CompletedAt { get; set; }
    public int? CompletedByUserId { get; set; }
}

public class CreateClearanceDto
{
    public int LeaveRequestId { get; set; }
    public int ClearanceDepartmentId { get; set; }
}

public class UpdateClearanceDto
{
    public string Status { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public int? CompletedByUserId { get; set; }
}

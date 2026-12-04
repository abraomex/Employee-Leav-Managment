using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagment.Data.DTOs;

public class ClearanceDto
{
    public int Id { get; set; }
    public string ClearanceNumber { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int LeaveRequestId { get; set; }
    public int ClearanceDepartmentId { get; set; }
    public string ClearanceDepartmentName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public DateTime? CompletedAt { get; set; }
}

public class CreateClearanceDto
{
    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }

    [Range(1, int.MaxValue)]
    public int LeaveRequestId { get; set; }

    [Range(1, int.MaxValue)]
    public int ClearanceDepartmentId { get; set; }
}

public class UpdateClearanceDto
{
    [Required, StringLength(30)]
    public string Status { get; set; } = string.Empty;

    [StringLength(500)]
    public string Comments { get; set; } = string.Empty;
}

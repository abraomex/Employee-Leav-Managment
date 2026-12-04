namespace EmployeeLeaveManagment.Data.DTOs;

public class AuditLogDto
{
    public long Id { get; set; }
    public int? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public int? EntityId { get; set; }
    public DateTime CreatedAt { get; set; }
}

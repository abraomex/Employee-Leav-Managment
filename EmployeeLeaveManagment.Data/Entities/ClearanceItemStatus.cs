namespace EmployeeLeaveManagment.Data.Entities;

public class ClearanceItemStatus
{
    public int Id { get; set; }
    public int ClearanceId { get; set; }
    public Clearance Clearance { get; set; } = null!;
    public int ClearanceItemId { get; set; }
    public ClearanceItem ClearanceItem { get; set; } = null!;
    public bool IsCleared { get; set; }
    public int? ClearedByUserId { get; set; }
    public User? ClearedByUser { get; set; }
    public DateTime? ClearedAt { get; set; }
}

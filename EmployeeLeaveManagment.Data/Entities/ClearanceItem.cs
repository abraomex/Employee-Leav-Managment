namespace EmployeeLeaveManagment.Data.Entities;

public class ClearanceItem
{
    public int Id { get; set; }
    public int ClearanceDepartmentId { get; set; }
    public ClearanceDepartment ClearanceDepartment { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public ICollection<ClearanceItemStatus> ItemStatuses { get; set; } = new List<ClearanceItemStatus>();
}

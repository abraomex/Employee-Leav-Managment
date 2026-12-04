namespace EmployeeLeaveManagment.Data.Entities;

public class ClearanceDepartment
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public ICollection<Clearance> Clearances { get; set; } = new List<Clearance>();
    public ICollection<ClearanceItem> Items { get; set; } = new List<ClearanceItem>();
}

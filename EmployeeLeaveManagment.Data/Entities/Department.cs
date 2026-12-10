namespace EmployeeLeaveManagment.Data.Entities;

public class Department
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? ManagerEmployeeId { get; set; }
    public Employee? ManagerEmployee { get; set; }
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<ClearanceDepartment> ClearanceDepartments { get; set; } = new List<ClearanceDepartment>();
}

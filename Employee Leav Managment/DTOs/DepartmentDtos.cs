namespace EmployeeLeaveManagment.Desktop.DTOs;

public class DepartmentDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? ManagerEmployeeId { get; set; }
    public string ManagerEmployeeName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
}

public class CreateDepartmentDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? ManagerEmployeeId { get; set; }
}

public class UpdateDepartmentDto : CreateDepartmentDto
{
}

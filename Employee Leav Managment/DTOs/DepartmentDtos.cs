namespace EmployeeLeaveManagment.Desktop.DTOs;

public class DepartmentDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string HeadName { get; set; } = string.Empty;
    public int ActivePersonnel { get; set; }
}

public class CreateDepartmentDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string HeadName { get; set; } = string.Empty;
    public int ActivePersonnel { get; set; }
}

public class UpdateDepartmentDto : CreateDepartmentDto
{
}

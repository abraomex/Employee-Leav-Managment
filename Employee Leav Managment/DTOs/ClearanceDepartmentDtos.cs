namespace EmployeeLeaveManagment.Desktop.DTOs;

public class ClearanceDepartmentDto
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public List<ClearanceItemDto> Items { get; set; } = new();
}

public class ClearanceItemDto
{
    public int Id { get; set; }
    public int ClearanceDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
}

public class CreateClearanceDepartmentDto
{
    public int DepartmentId { get; set; }
}

public class CreateClearanceItemDto
{
    public int ClearanceDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsRequired { get; set; } = true;
}

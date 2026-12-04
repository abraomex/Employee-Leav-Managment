using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagment.Data.DTOs;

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
    [Required, StringLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(150)]
    public string HeadName { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int ActivePersonnel { get; set; }
}

public class UpdateDepartmentDto : CreateDepartmentDto
{
}

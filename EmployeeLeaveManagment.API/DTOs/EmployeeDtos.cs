using System.ComponentModel.DataAnnotations;
using EmployeeLeaveManagment.Contracts;

namespace EmployeeLeaveManagment.API.DTOs;

public class EmployeeDto
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public DateTime? HireDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
}

public class CreateEmployeeDto
{
    [Required, StringLength(50)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Gender { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [StringLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(100)]
    public string JobTitle { get; set; } = string.Empty;

    public DateTime? HireDate { get; set; }

    [Required, StringLength(30)]
    public string Status { get; set; } = EmployeeStatus.Active;

    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }
}

public class UpdateEmployeeDto : CreateEmployeeDto
{
}

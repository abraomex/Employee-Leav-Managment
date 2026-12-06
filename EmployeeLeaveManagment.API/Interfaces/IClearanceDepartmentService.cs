using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IClearanceDepartmentService
{
    Task<List<ClearanceDepartmentDto>> GetAllAsync();
    Task<bool> CreateAsync(CreateClearanceDepartmentDto dto);
    Task<bool> AddItemAsync(int clearanceDepartmentId, CreateClearanceItemDto dto);
}

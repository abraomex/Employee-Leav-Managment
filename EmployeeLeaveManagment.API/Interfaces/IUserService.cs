using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateUserDto dto);
    Task<bool> DeleteAsync(int id);
}

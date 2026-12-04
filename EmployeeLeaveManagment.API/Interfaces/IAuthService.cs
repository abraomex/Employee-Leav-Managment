using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken = default);
    bool HasRole(LoginResponseDto loginResponse, string roleKey);
}

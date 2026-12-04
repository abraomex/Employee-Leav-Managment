using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class AuthService(AppDbContext dbContext) : IAuthService
{
    public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken = default)
    {
        string login = loginDto.UserName.Trim();

        var user = await dbContext.Users
            .AsNoTracking()
            .Include(item => item.Employee)
            .Include(item => item.UserRoles)
                .ThenInclude(item => item.Role)
            .FirstOrDefaultAsync(
                item => item.IsActive
                    && (item.UserName == login || item.Employee.Email == login)
                    && item.PasswordHash == loginDto.Password,
                cancellationToken);

        var role = user?.UserRoles
            .Where(item => item.Role.IsActive)
            .Select(item => item.Role)
            .FirstOrDefault();

        if (user is null || role is null)
        {
            return null;
        }

        return new LoginResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName,
            EmployeeName = user.Employee.FullName,
            RoleName = role.Name,
            RoleKey = role.Key
        };
    }

    public bool HasRole(LoginResponseDto loginResponse, string roleKey)
    {
        return string.Equals(loginResponse.RoleKey, roleKey, StringComparison.OrdinalIgnoreCase);
    }
}

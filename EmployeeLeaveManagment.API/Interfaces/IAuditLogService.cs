using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IAuditLogService
{
    Task<List<AuditLogDto>> GetAllAsync();
    Task<AuditLogDto?> GetByIdAsync(long id);
    Task<List<AuditLogDto>> GetByUserIdAsync(int userId);
}

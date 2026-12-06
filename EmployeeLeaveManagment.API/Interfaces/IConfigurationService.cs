using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IConfigurationService
{
    Task<List<SettingDto>> GetSettingsAsync(string category);
    Task<bool> CreateSettingAsync(string category, SettingInputDto dto);
    Task<bool> UpdateSettingAsync(int id, SettingInputDto dto);
    Task<bool> DeleteSettingAsync(int id);
}

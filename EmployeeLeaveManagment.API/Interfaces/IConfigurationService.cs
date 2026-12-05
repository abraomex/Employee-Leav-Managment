using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IConfigurationService
{
    Task<List<LeaveSettingDto>> GetLeaveSettingsAsync();
    Task<bool> CreateLeaveSettingAsync(SettingInputDto dto);
    Task<bool> UpdateLeaveSettingAsync(int id, SettingInputDto dto);
    Task<bool> DeleteLeaveSettingAsync(int id);

    Task<List<ApprovalSettingDto>> GetApprovalSettingsAsync();
    Task<bool> CreateApprovalSettingAsync(SettingInputDto dto);
    Task<bool> UpdateApprovalSettingAsync(int id, SettingInputDto dto);
    Task<bool> DeleteApprovalSettingAsync(int id);

    Task<List<ClearanceSettingDto>> GetClearanceSettingsAsync();
    Task<bool> CreateClearanceSettingAsync(SettingInputDto dto);
    Task<bool> UpdateClearanceSettingAsync(int id, SettingInputDto dto);
    Task<bool> DeleteClearanceSettingAsync(int id);
}

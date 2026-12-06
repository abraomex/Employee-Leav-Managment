using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class ConfigurationService : IConfigurationService
{
    private readonly AppDbContext _context;

    public ConfigurationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaveSettingDto>> GetLeaveSettingsAsync()
    {
        return await _context.LeaveSettings
            .Select(setting => new LeaveSettingDto
            {
                Id = setting.Id,
                Name = setting.Name,
                Value = setting.Value
            })
            .ToListAsync();
    }

    public async Task<bool> CreateLeaveSettingAsync(SettingInputDto dto)
    {
        LeaveSetting setting = new()
        {
            Name = dto.Name,
            Value = dto.Value
        };

        await _context.LeaveSettings.AddAsync(setting);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateLeaveSettingAsync(int id, SettingInputDto dto)
    {
        LeaveSetting? setting = await _context.LeaveSettings.FindAsync(id);

        if (setting is null)
        {
            return false;
        }

        setting.Name = dto.Name;
        setting.Value = dto.Value;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteLeaveSettingAsync(int id)
    {
        LeaveSetting? setting = await _context.LeaveSettings.FindAsync(id);

        if (setting is null)
        {
            return false;
        }

        _context.LeaveSettings.Remove(setting);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<List<ApprovalSettingDto>> GetApprovalSettingsAsync()
    {
        return await _context.ApprovalSettings
            .Select(setting => new ApprovalSettingDto
            {
                Id = setting.Id,
                Name = setting.Name,
                Value = setting.Value
            })
            .ToListAsync();
    }

    public async Task<bool> CreateApprovalSettingAsync(SettingInputDto dto)
    {
        ApprovalSetting setting = new()
        {
            Name = dto.Name,
            Value = dto.Value
        };

        await _context.ApprovalSettings.AddAsync(setting);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateApprovalSettingAsync(int id, SettingInputDto dto)
    {
        ApprovalSetting? setting = await _context.ApprovalSettings.FindAsync(id);

        if (setting is null)
        {
            return false;
        }

        setting.Name = dto.Name;
        setting.Value = dto.Value;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteApprovalSettingAsync(int id)
    {
        ApprovalSetting? setting = await _context.ApprovalSettings.FindAsync(id);

        if (setting is null)
        {
            return false;
        }

        _context.ApprovalSettings.Remove(setting);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<List<ClearanceSettingDto>> GetClearanceSettingsAsync()
    {
        return await _context.ClearanceSettings
            .Select(setting => new ClearanceSettingDto
            {
                Id = setting.Id,
                Name = setting.Name,
                Value = setting.Value
            })
            .ToListAsync();
    }

    public async Task<bool> CreateClearanceSettingAsync(SettingInputDto dto)
    {
        ClearanceSetting setting = new()
        {
            Name = dto.Name,
            Value = dto.Value
        };

        await _context.ClearanceSettings.AddAsync(setting);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateClearanceSettingAsync(int id, SettingInputDto dto)
    {
        ClearanceSetting? setting = await _context.ClearanceSettings.FindAsync(id);

        if (setting is null)
        {
            return false;
        }

        setting.Name = dto.Name;
        setting.Value = dto.Value;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteClearanceSettingAsync(int id)
    {
        ClearanceSetting? setting = await _context.ClearanceSettings.FindAsync(id);

        if (setting is null)
        {
            return false;
        }

        _context.ClearanceSettings.Remove(setting);
        return await _context.SaveChangesAsync() > 0;
    }
}

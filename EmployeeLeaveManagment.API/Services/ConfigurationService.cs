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

    public async Task<List<SettingDto>> GetSettingsAsync(string category)
    {
        return await _context.Settings
            .Where(setting => setting.Category == category)
            .Select(setting => new SettingDto
            {
                Id = setting.Id,
                Category = setting.Category,
                Name = setting.Name,
                Value = setting.Value
            })
            .ToListAsync();
    }

    public async Task<bool> CreateSettingAsync(string category, SettingInputDto dto)
    {
        Setting setting = new()
        {
            Category = category,
            Name = dto.Name,
            Value = dto.Value
        };

        await _context.Settings.AddAsync(setting);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateSettingAsync(int id, SettingInputDto dto)
    {
        Setting? setting = await _context.Settings.FindAsync(id);

        if (setting is null)
        {
            return false;
        }

        setting.Name = dto.Name;
        setting.Value = dto.Value;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteSettingAsync(int id)
    {
        Setting? setting = await _context.Settings.FindAsync(id);

        if (setting is null)
        {
            return false;
        }

        _context.Settings.Remove(setting);
        return await _context.SaveChangesAsync() > 0;
    }
}

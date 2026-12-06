using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigurationController : ControllerBase
    {
        private readonly IConfigurationService _configurationService;

        public ConfigurationController(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }

        [HttpGet("{category}")]
        public async Task<ActionResult<List<SettingDto>>> GetSettings(string category)
        {
            return Ok(await _configurationService.GetSettingsAsync(category));
        }

        [HttpPost("{category}")]
        public async Task<IActionResult> CreateSetting(string category, SettingInputDto dto)
        {
            bool created = await _configurationService.CreateSettingAsync(category, dto);
            return created ? Ok() : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSetting(int id, SettingInputDto dto)
        {
            bool updated = await _configurationService.UpdateSettingAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSetting(int id)
        {
            bool deleted = await _configurationService.DeleteSettingAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}

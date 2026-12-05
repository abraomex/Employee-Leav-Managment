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

        [HttpGet("leave-settings")]
        public async Task<ActionResult<List<LeaveSettingDto>>> GetLeaveSettings()
        {
            return Ok(await _configurationService.GetLeaveSettingsAsync());
        }

        [HttpPost("leave-settings")]
        public async Task<IActionResult> CreateLeaveSetting(SettingInputDto dto)
        {
            bool created = await _configurationService.CreateLeaveSettingAsync(dto);
            return created ? Ok() : BadRequest();
        }

        [HttpPut("leave-settings/{id}")]
        public async Task<IActionResult> UpdateLeaveSetting(int id, SettingInputDto dto)
        {
            bool updated = await _configurationService.UpdateLeaveSettingAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("leave-settings/{id}")]
        public async Task<IActionResult> DeleteLeaveSetting(int id)
        {
            bool deleted = await _configurationService.DeleteLeaveSettingAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        [HttpGet("approval-settings")]
        public async Task<ActionResult<List<ApprovalSettingDto>>> GetApprovalSettings()
        {
            return Ok(await _configurationService.GetApprovalSettingsAsync());
        }

        [HttpPost("approval-settings")]
        public async Task<IActionResult> CreateApprovalSetting(SettingInputDto dto)
        {
            bool created = await _configurationService.CreateApprovalSettingAsync(dto);
            return created ? Ok() : BadRequest();
        }

        [HttpPut("approval-settings/{id}")]
        public async Task<IActionResult> UpdateApprovalSetting(int id, SettingInputDto dto)
        {
            bool updated = await _configurationService.UpdateApprovalSettingAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("approval-settings/{id}")]
        public async Task<IActionResult> DeleteApprovalSetting(int id)
        {
            bool deleted = await _configurationService.DeleteApprovalSettingAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        [HttpGet("clearance-settings")]
        public async Task<ActionResult<List<ClearanceSettingDto>>> GetClearanceSettings()
        {
            return Ok(await _configurationService.GetClearanceSettingsAsync());
        }

        [HttpPost("clearance-settings")]
        public async Task<IActionResult> CreateClearanceSetting(SettingInputDto dto)
        {
            bool created = await _configurationService.CreateClearanceSettingAsync(dto);
            return created ? Ok() : BadRequest();
        }

        [HttpPut("clearance-settings/{id}")]
        public async Task<IActionResult> UpdateClearanceSetting(int id, SettingInputDto dto)
        {
            bool updated = await _configurationService.UpdateClearanceSettingAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("clearance-settings/{id}")]
        public async Task<IActionResult> DeleteClearanceSetting(int id)
        {
            bool deleted = await _configurationService.DeleteClearanceSettingAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}

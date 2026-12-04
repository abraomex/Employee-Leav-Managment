using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveTypesController : ControllerBase
    {
        private readonly ILeaveTypeService _leaveTypeService;

        public LeaveTypesController(ILeaveTypeService leaveTypeService)
        {
            _leaveTypeService = leaveTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LeaveTypeDto>>> GetAll()
        {
            return Ok(await _leaveTypeService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LeaveTypeDto>> GetById(int id)
        {
            LeaveTypeDto? leaveType = await _leaveTypeService.GetByIdAsync(id);

            if (leaveType is null)
            {
                return NotFound();
            }

            return Ok(leaveType);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLeaveTypeDto dto)
        {
            bool created = await _leaveTypeService.CreateAsync(dto);
            return created ? Ok() : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateLeaveTypeDto dto)
        {
            bool updated = await _leaveTypeService.UpdateAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _leaveTypeService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}

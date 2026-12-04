using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveEntitlementsController : ControllerBase
    {
        private readonly ILeaveEntitlementService _leaveEntitlementService;

        public LeaveEntitlementsController(ILeaveEntitlementService leaveEntitlementService)
        {
            _leaveEntitlementService = leaveEntitlementService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LeaveEntitlementDto>>> GetAll()
        {
            return Ok(await _leaveEntitlementService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LeaveEntitlementDto>> GetById(int id)
        {
            LeaveEntitlementDto? entitlement = await _leaveEntitlementService.GetByIdAsync(id);

            if (entitlement is null)
            {
                return NotFound();
            }

            return Ok(entitlement);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLeaveEntitlementDto dto)
        {
            bool created = await _leaveEntitlementService.CreateAsync(dto);
            return created ? Ok() : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateLeaveEntitlementDto dto)
        {
            bool updated = await _leaveEntitlementService.UpdateAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _leaveEntitlementService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}

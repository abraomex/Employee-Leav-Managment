using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClearancesController : ControllerBase
    {
        private readonly IClearanceService _clearanceService;

        public ClearancesController(IClearanceService clearanceService)
        {
            _clearanceService = clearanceService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ClearanceDto>>> GetAll()
        {
            return Ok(await _clearanceService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClearanceDto>> GetById(int id)
        {
            ClearanceDto? clearance = await _clearanceService.GetByIdAsync(id);

            if (clearance is null)
            {
                return NotFound();
            }

            return Ok(clearance);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateClearanceDto dto)
        {
            bool created = await _clearanceService.CreateAsync(dto);
            return created ? Ok() : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateClearanceDto dto)
        {
            bool updated = await _clearanceService.UpdateAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _clearanceService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}

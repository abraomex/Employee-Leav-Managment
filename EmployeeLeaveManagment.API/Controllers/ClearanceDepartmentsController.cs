using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClearanceDepartmentsController : ControllerBase
    {
        private readonly IClearanceDepartmentService _clearanceDepartmentService;

        public ClearanceDepartmentsController(IClearanceDepartmentService clearanceDepartmentService)
        {
            _clearanceDepartmentService = clearanceDepartmentService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ClearanceDepartmentDto>>> GetAll()
        {
            return Ok(await _clearanceDepartmentService.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateClearanceDepartmentDto dto)
        {
            bool created = await _clearanceDepartmentService.CreateAsync(dto);
            return created ? Ok() : BadRequest();
        }

        [HttpPost("{id}/items")]
        public async Task<IActionResult> AddItem(int id, CreateClearanceItemDto dto)
        {
            bool created = await _clearanceDepartmentService.AddItemAsync(id, dto);
            return created ? Ok() : BadRequest();
        }
    }
}

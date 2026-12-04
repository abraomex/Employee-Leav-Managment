using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionsController : ControllerBase
    {
        private readonly IPermissionService _permissionService;

        public PermissionsController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        [HttpGet]
        public async Task<ActionResult<List<PermissionDto>>> GetAll()
        {
            return Ok(await _permissionService.GetAllAsync());
        }

        [HttpGet("role/{roleId}")]
        public async Task<ActionResult<List<PermissionDto>>> GetByRoleId(int roleId)
        {
            return Ok(await _permissionService.GetByRoleIdAsync(roleId));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePermissionDto dto)
        {
            bool created = await _permissionService.CreateAsync(dto);
            return created ? Ok() : BadRequest();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _permissionService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}

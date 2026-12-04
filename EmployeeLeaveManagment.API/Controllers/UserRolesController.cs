using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRolesController : ControllerBase
    {
        private readonly IUserRoleService _userRoleService;

        public UserRolesController(IUserRoleService userRoleService)
        {
            _userRoleService = userRoleService;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserRoleDto>>> GetAll()
        {
            return Ok(await _userRoleService.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Assign(CreateUserRoleDto dto)
        {
            bool assigned = await _userRoleService.AssignAsync(dto);
            return assigned ? Ok() : BadRequest();
        }

        [HttpDelete("{userId}/{roleId}")]
        public async Task<IActionResult> Remove(int userId, int roleId)
        {
            bool removed = await _userRoleService.RemoveAsync(userId, roleId);
            return removed ? NoContent() : NotFound();
        }
    }
}

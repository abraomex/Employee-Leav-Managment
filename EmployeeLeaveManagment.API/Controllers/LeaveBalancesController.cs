using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveBalancesController : ControllerBase
    {
        private readonly ILeaveBalanceService _leaveBalanceService;

        public LeaveBalancesController(ILeaveBalanceService leaveBalanceService)
        {
            _leaveBalanceService = leaveBalanceService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LeaveBalanceDto>>> GetAll()
        {
            return Ok(await _leaveBalanceService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LeaveBalanceDto>> GetById(int id)
        {
            LeaveBalanceDto? balance = await _leaveBalanceService.GetByIdAsync(id);

            if (balance is null)
            {
                return NotFound();
            }

            return Ok(balance);
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<List<LeaveBalanceDto>>> GetByEmployee(int employeeId)
        {
            return Ok(await _leaveBalanceService.GetByEmployeeIdAsync(employeeId));
        }

        [HttpPost("generate")]
        public async Task<ActionResult<int>> GenerateCurrentYear()
        {
            return Ok(await _leaveBalanceService.GenerateCurrentYearAsync());
        }
    }
}

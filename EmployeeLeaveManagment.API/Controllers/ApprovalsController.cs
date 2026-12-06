using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalsController : ControllerBase
    {
        private readonly IApprovalService _approvalService;

        public ApprovalsController(IApprovalService approvalService)
        {
            _approvalService = approvalService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ApprovalDto>>> GetAll()
        {
            return Ok(await _approvalService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApprovalDto>> GetById(int id)
        {
            ApprovalDto? approval = await _approvalService.GetByIdAsync(id);

            if (approval is null)
            {
                return NotFound();
            }

            return Ok(approval);
        }

        [HttpGet("leave-request/{leaveRequestId}")]
        public async Task<ActionResult<List<ApprovalDto>>> GetByLeaveRequest(int leaveRequestId)
        {
            return Ok(await _approvalService.GetByLeaveRequestIdAsync(leaveRequestId));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateApprovalDto dto)
        {
            bool updated = await _approvalService.UpdateAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _approvalService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}

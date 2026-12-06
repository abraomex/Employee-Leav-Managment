using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalWorkflowsController : ControllerBase
    {
        private readonly IApprovalWorkflowService _approvalWorkflowService;

        public ApprovalWorkflowsController(IApprovalWorkflowService approvalWorkflowService)
        {
            _approvalWorkflowService = approvalWorkflowService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ApprovalWorkflowDto>>> GetAll()
        {
            return Ok(await _approvalWorkflowService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApprovalWorkflowDto>> GetById(int id)
        {
            ApprovalWorkflowDto? workflow = await _approvalWorkflowService.GetByIdAsync(id);

            if (workflow is null)
            {
                return NotFound();
            }

            return Ok(workflow);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateApprovalWorkflowDto dto)
        {
            bool created = await _approvalWorkflowService.CreateAsync(dto);
            return created ? Ok() : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateApprovalWorkflowDto dto)
        {
            bool updated = await _approvalWorkflowService.UpdateAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _approvalWorkflowService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}

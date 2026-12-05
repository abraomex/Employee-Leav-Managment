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
        private readonly IApprovalWorkflowService _workflowService;

        public ApprovalWorkflowsController(IApprovalWorkflowService workflowService)
        {
            _workflowService = workflowService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ApprovalWorkflowDto>>> GetAll()
        {
            return Ok(await _workflowService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApprovalWorkflowDto>> GetById(int id)
        {
            ApprovalWorkflowDto? workflow = await _workflowService.GetByIdAsync(id);

            if (workflow is null)
            {
                return NotFound();
            }

            return Ok(workflow);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateApprovalWorkflowDto dto)
        {
            bool created = await _workflowService.CreateAsync(dto);
            return created ? Ok() : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateApprovalWorkflowDto dto)
        {
            bool updated = await _workflowService.UpdateAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _workflowService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        [HttpPost("steps")]
        public async Task<IActionResult> AddStep(CreateApprovalStepDto dto)
        {
            bool added = await _workflowService.AddStepAsync(dto);
            return added ? Ok() : BadRequest();
        }

        [HttpDelete("steps/{id}")]
        public async Task<IActionResult> RemoveStep(int id)
        {
            bool removed = await _workflowService.RemoveStepAsync(id);
            return removed ? NoContent() : NotFound();
        }
    }
}

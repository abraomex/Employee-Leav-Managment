using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalStepsController : ControllerBase
    {
        private readonly IApprovalStepService _approvalStepService;

        public ApprovalStepsController(IApprovalStepService approvalStepService)
        {
            _approvalStepService = approvalStepService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ApprovalStepDto>>> GetAll()
        {
            return Ok(await _approvalStepService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApprovalStepDto>> GetById(int id)
        {
            ApprovalStepDto? step = await _approvalStepService.GetByIdAsync(id);

            if (step is null)
            {
                return NotFound();
            }

            return Ok(step);
        }

        [HttpGet("workflow/{workflowId}")]
        public async Task<ActionResult<List<ApprovalStepDto>>> GetByWorkflow(int workflowId)
        {
            return Ok(await _approvalStepService.GetByWorkflowIdAsync(workflowId));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateApprovalStepDto dto)
        {
            bool created = await _approvalStepService.CreateAsync(dto);
            return created ? Ok() : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateApprovalStepDto dto)
        {
            bool updated = await _approvalStepService.UpdateAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _approvalStepService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}

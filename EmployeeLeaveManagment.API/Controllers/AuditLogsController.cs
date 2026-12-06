using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogsController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public async Task<ActionResult<List<AuditLogDto>>> GetAll()
        {
            return Ok(await _auditLogService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuditLogDto>> GetById(long id)
        {
            AuditLogDto? log = await _auditLogService.GetByIdAsync(id);

            if (log is null)
            {
                return NotFound();
            }

            return Ok(log);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<AuditLogDto>>> GetByUser(int userId)
        {
            return Ok(await _auditLogService.GetByUserIdAsync(userId));
        }
    }
}

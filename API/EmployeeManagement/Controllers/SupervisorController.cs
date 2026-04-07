using EmployeeManagement.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupervisorController : ControllerBase
    {
        private readonly HRDbContext _hRDbContext;

        public SupervisorController(HRDbContext hRDbContext)
        {
            _hRDbContext = hRDbContext;
        }
        [HttpGet("{EmployeeId}")]
        public async Task<ActionResult<string>> GetEmployeeSupervisor(int EmployeeId)
        {
            //Get employee Position Id
            var employee = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.EmployeeId == EmployeeId);
            var positionId = employee.PossitionId;

            //Get reports to position of that position
            var position = await _hRDbContext.position.FirstOrDefaultAsync(p => p.Id == positionId);
            var reportsToPosition = Convert.ToInt32(position.ReportsToPossion);

            var employee2 = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.PossitionId == reportsToPosition);

            return employee2.EmployeeId.ToString();

        }
    }
}

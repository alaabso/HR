using Data.Models.Dto;
using EmployeeManagement.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveBalanceController : ControllerBase
    {
        private readonly HRDbContext _hRDbContext;

        public LeaveBalanceController(HRDbContext hRDbContext)
        {
            this._hRDbContext = hRDbContext;
        }
        
        [HttpGet("All")]

        public async Task<ActionResult<LeaveSummaryDto>> GetLeaveSummaryAll()
        {
            if (this._hRDbContext.employees == null || this._hRDbContext.leaves == null)
            {
                return NotFound();
            }

            var leaves = await _hRDbContext.leaves.ToListAsync();
            var employees = await _hRDbContext.employees.ToListAsync();
            var leaveDetails = (from leave in leaves

                                join employee in employees on leave.EmployeeId equals employee.EmployeeId

                                select new LeaveSummaryDto
                                {
                                    EmployeeId = leave.EmployeeId,
                                    FullName = employee.FullName,
                                    Days = leave.Days,
                                    Supervisor = leave.SupervisorId,
                                }

                    ).ToList();

            decimal days = 0.0m;

            //var leaveSummaryDtos = new List<LeaveSummaryDto>();
            foreach (var leaveDetail in leaveDetails.GroupBy(e => e.EmployeeId).Select(e => e.First()))
            {
                //decimal days = leaveDetail.Days;
                var leaveSummaryDto = new LeaveSummaryDto()
                {
                    EmployeeId = leaveDetail.EmployeeId,
                    Days = leaveDetails.Where(employeedid => employeedid.EmployeeId == leaveDetail.EmployeeId).Sum(l => l.Days),
                    FullName = leaveDetail.FullName,
                    Supervisor = leaveDetail.Supervisor,
                };
                days += leaveSummaryDto.Days;

                //leaveSummaryDtos.Add(leaveSummaryDto);
            }

            return Ok(days);
        }
    }
}

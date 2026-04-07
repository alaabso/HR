using Data.Models.Dto;
using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Migrations;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Security.AccessControl;
using Newtonsoft.Json;


namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly HRDbContext _hRDbContext;
        private int eployeeId;

        public LeaveController(HRDbContext hRDbContext)
        {
            this._hRDbContext = hRDbContext;
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<LeaveDetailsDto>>> GetAllLeaves()
        {
            var employees = await this._hRDbContext.employees.ToListAsync();
            var leaves = await this._hRDbContext.leaves.ToListAsync();
            var leaveDetails = (from leave in leaves
                                join employee in employees
                                on leave.EmployeeId equals employee.EmployeeId
                                //where leave.Id == 6
                                select new LeaveDetailsDto
                                {
                                    Id = leave.Id,
                                    EmployeeId = leave.EmployeeId,
                                    FullName = employee.FullName,
                                    Days = leave.Days,
                                    LeaveType = leave.LeaveType,
                                    Comment = leave.Comment,
                                    CreatedDate = leave.CreatedDate,
                                    StartDate = leave.StartDate,
                                    EndDate = leave.EndDate,
                                    Status = leave.Status,
                                    CreatedBy = leave.CreatedBy,
                                    ModifiedBy = leave.ModifiedBy,
                                    ModifiedDate = leave.ModifiedDate
                                }
                                ).OrderBy(leave => leave.Id).Reverse().ToList();

            return leaveDetails;
        }

        [HttpGet("employee/{EmployeeId}")]
        public async Task<ActionResult<IEnumerable<LeaveDetailsDto>>> GetAllLeavesByEmployee(int EmployeeId)
        {
            if(this._hRDbContext.employees == null || this._hRDbContext.leaves == null)
            {
                return NotFound();
            }

            var employees = await this._hRDbContext.employees.ToListAsync();
            var leaves = await this._hRDbContext.leaves.ToListAsync();
            var leaveDetails = (from leave in leaves
                                join employee in employees
                                on leave.EmployeeId equals employee.EmployeeId
                                where leave.EmployeeId == EmployeeId
                                select new LeaveDetailsDto
                                {
                                    Id = leave.Id,
                                    EmployeeId = leave.EmployeeId,
                                    FullName = employee.FullName,
                                    Days = leave.Days,
                                    LeaveType = leave.LeaveType,
                                    Comment = leave.Comment,
                                    CreatedDate = leave.CreatedDate,
                                    StartDate = leave.StartDate,
                                    EndDate = leave.EndDate,
                                    Status = leave.Status,
                                    CreatedBy = leave.CreatedBy,
                                    ModifiedBy = leave.ModifiedBy,
                                    ModifiedDate = leave.ModifiedDate
                                }
                                ).OrderBy(leave => leave.Id).Reverse().ToList();

            return leaveDetails;
        }

        [HttpGet("supervisor/{SupervisorId}")]
        public async Task<ActionResult<IEnumerable<LeaveDetailsDto>>> GetAllLeavesBySupvervisor(int SupervisorId)
        {
            if (this._hRDbContext.employees == null || this._hRDbContext.leaves == null)
            {
                return NotFound();
            }

            var employees = await this._hRDbContext.employees.ToListAsync();
            var leaves = await this._hRDbContext.leaves.ToListAsync();
            var leaveDetails = (from leave in leaves
                                join employee in employees
                                on leave.EmployeeId equals employee.EmployeeId
                                where leave.SupervisorId == SupervisorId 
                                select new LeaveDetailsDto
                                {
                                    Id = leave.Id,
                                    EmployeeId = leave.EmployeeId,
                                    FullName = employee.FullName,
                                    Days = leave.Days,
                                    LeaveType = leave.LeaveType,
                                    Comment = leave.Comment,
                                    CreatedDate = leave.CreatedDate,
                                    StartDate = leave.StartDate,
                                    EndDate = leave.EndDate,
                                    Status = leave.Status,
                                    CreatedBy = leave.CreatedBy,
                                    ModifiedBy = leave.ModifiedBy,
                                    ModifiedDate = leave.ModifiedDate
                                }
                                ).Where(l => l.Status == "Pending").OrderBy(leave => leave.Id).Reverse().ToList();

            return leaveDetails;
        }

        [HttpGet("active/{SupervisorId}")]
        public async Task<ActionResult<IEnumerable<LeaveDetailsDto>>> GetAllActiveLeavesBySupvervisor(int SupervisorId)
        {
            if (this._hRDbContext.employees == null || this._hRDbContext.leaves == null)
            {
                return NotFound();
            }

            var employees = await this._hRDbContext.employees.ToListAsync();
            var leaves = await this._hRDbContext.leaves.ToListAsync();
            var leaveDetails = (from leave in leaves
                                join employee in employees
                                on leave.EmployeeId equals employee.EmployeeId
                                where leave.SupervisorId == SupervisorId
                                select new LeaveDetailsDto
                                {
                                    Id = leave.Id,
                                    EmployeeId = leave.EmployeeId,
                                    FullName = employee.FullName,
                                    Days = leave.Days,
                                    LeaveType = leave.LeaveType,
                                    Comment = leave.Comment,
                                    CreatedDate = leave.CreatedDate,
                                    StartDate = leave.StartDate,
                                    EndDate = leave.EndDate,
                                    Status = leave.Status,
                                    CreatedBy = leave.CreatedBy,
                                    ModifiedBy = leave.ModifiedBy,
                                    ModifiedDate = leave.ModifiedDate
                                }
                                ).Where(l => l.Status == "Active").OrderBy(leave => leave.Id).Reverse().ToList();

            return leaveDetails;
        }

        [HttpGet("completed/{SupervisorId}")]
        public async Task<ActionResult<IEnumerable<LeaveDetailsDto>>> GetCompletedLeavesBySupvervisor(int SupervisorId)
        {
            if (this._hRDbContext.employees == null || this._hRDbContext.leaves == null)
            {
                return NotFound();
            }

            var employees = await this._hRDbContext.employees.ToListAsync();
            var leaves = await this._hRDbContext.leaves.ToListAsync();
            var leaveDetails = (from leave in leaves
                                join employee in employees
                                on leave.EmployeeId equals employee.EmployeeId
                                where leave.SupervisorId == SupervisorId
                                select new LeaveDetailsDto
                                {
                                    Id = leave.Id,
                                    EmployeeId = leave.EmployeeId,
                                    FullName = employee.FullName,
                                    Days = leave.Days,
                                    LeaveType = leave.LeaveType,
                                    Comment = leave.Comment,
                                    CreatedDate = leave.CreatedDate,
                                    StartDate = leave.StartDate,
                                    EndDate = leave.EndDate,
                                    Status = leave.Status,
                                    CreatedBy = leave.CreatedBy,
                                    ModifiedBy = leave.ModifiedBy,
                                    ModifiedDate = leave.ModifiedDate
                                }
                                ).Where(l => l.Status == "Completed").OrderBy(leave => leave.Id).Reverse().ToList();

            return leaveDetails;
        }


        //HR ADMIN BEGIN
        [HttpGet("hr")]
        public async Task<ActionResult<IEnumerable<LeaveDetailsDto>>> GetAllLeavesByHr()
        {
            if (this._hRDbContext.employees == null || this._hRDbContext.leaves == null)
            {
                return NotFound();
            }

            var employees = await this._hRDbContext.employees.ToListAsync();
            var leaves = await this._hRDbContext.leaves.ToListAsync();
            var leaveDetails = (from leave in leaves
                                join employee in employees
                                on leave.EmployeeId equals employee.EmployeeId
                                select new LeaveDetailsDto
                                {
                                    Id = leave.Id,
                                    EmployeeId = leave.EmployeeId,
                                    FullName = employee.FullName,
                                    Days = leave.Days,
                                    LeaveType = leave.LeaveType,
                                    Comment = leave.Comment,
                                    CreatedDate = leave.CreatedDate,
                                    StartDate = leave.StartDate,
                                    EndDate = leave.EndDate,
                                    Status = leave.Status,
                                    CreatedBy = leave.CreatedBy,
                                    ModifiedBy = leave.ModifiedBy,
                                    ModifiedDate = leave.ModifiedDate
                                }
                                ).Where(l => l.Status == "Approved by line manager").OrderBy(leave => leave.Id).Reverse().ToList();

            return leaveDetails;
        }

        [HttpGet("hr/active")]
        public async Task<ActionResult<IEnumerable<LeaveDetailsDto>>> GetAllActiveLeavesByHr()
        {
            if (this._hRDbContext.employees == null || this._hRDbContext.leaves == null)
            {
                return NotFound();
            }

            var employees = await this._hRDbContext.employees.ToListAsync();
            var leaves = await this._hRDbContext.leaves.ToListAsync();
            var leaveDetails = (from leave in leaves
                                join employee in employees
                                on leave.EmployeeId equals employee.EmployeeId
                                select new LeaveDetailsDto
                                {
                                    Id = leave.Id,
                                    EmployeeId = leave.EmployeeId,
                                    FullName = employee.FullName,
                                    Days = leave.Days,
                                    LeaveType = leave.LeaveType,
                                    Comment = leave.Comment,
                                    CreatedDate = leave.CreatedDate,
                                    StartDate = leave.StartDate,
                                    EndDate = leave.EndDate,
                                    Status = leave.Status,
                                    CreatedBy = leave.CreatedBy,
                                    ModifiedBy = leave.ModifiedBy,
                                    ModifiedDate = leave.ModifiedDate
                                }
                                ).Where(l => l.Status == "Active").OrderBy(leave => leave.Id).Reverse().ToList();

            return leaveDetails;
        }

        [HttpGet("hr/completed")]
        public async Task<ActionResult<IEnumerable<LeaveDetailsDto>>> GetCompletedLeavesByHr()
        {
            if (this._hRDbContext.employees == null || this._hRDbContext.leaves == null)
            {
                return NotFound();
            }

            var employees = await this._hRDbContext.employees.ToListAsync();
            var leaves = await this._hRDbContext.leaves.ToListAsync();
            var leaveDetails = (from leave in leaves
                                join employee in employees
                                on leave.EmployeeId equals employee.EmployeeId
                                select new LeaveDetailsDto
                                {
                                    Id = leave.Id,
                                    EmployeeId = leave.EmployeeId,
                                    FullName = employee.FullName,
                                    Days = leave.Days,
                                    LeaveType = leave.LeaveType,
                                    Comment = leave.Comment,
                                    CreatedDate = leave.CreatedDate,
                                    StartDate = leave.StartDate,
                                    EndDate = leave.EndDate,
                                    Status = leave.Status,
                                    CreatedBy = leave.CreatedBy,
                                    ModifiedBy = leave.ModifiedBy,
                                    ModifiedDate = leave.ModifiedDate
                                }
                                ).Where(l => l.Status == "Completed").OrderBy(leave => leave.Id).Reverse().ToList();

            return leaveDetails;
        }
        //HR ADMIN END

        [HttpGet("GetLeaveSummaryAll")]

        public async Task<ActionResult<IEnumerable<LeaveSummaryDto>>> GetLeaveSummaryAll()
        {
            if (this._hRDbContext.employees == null || this._hRDbContext.leaves == null)
            {
                return NotFound();
            }

            //var leaveDetails = await _hRDbContext.leaves.Where(l => l.EmployeeId == EmployeeId).ToListAsync();
            var leaves = await _hRDbContext.leaves.ToListAsync();
            //var leaveDetails = await _hRDbContext.leaves.ToListAsync();
            var employees = await _hRDbContext.employees.ToListAsync();
            var leaveDetails = (from leave in leaves

                                join employee in employees on leave.EmployeeId equals employee.EmployeeId

                                select new LeaveSummaryDto
                                {
                                    EmployeeId = leave.EmployeeId,
                                    FullName = employee.FullName,
                                    Days = leave.Days,
                                    Supervisor = leave.SupervisorId,
                                    Company = employee.Company,
                                }

                    ).ToList();

            var leaveSummaryDtos = new List<LeaveSummaryDto>();
            foreach (var leaveDetail in leaveDetails.GroupBy(e => e.EmployeeId).Select(e => e.First()))
            {
                //decimal days = leaveDetail.Days;
                var leaveSummaryDto = new LeaveSummaryDto()
                {
                    EmployeeId = leaveDetail.EmployeeId,
                    Days = leaveDetails.Where(employeedid => employeedid.EmployeeId == leaveDetail.EmployeeId).Sum(l => l.Days),
                    FullName = leaveDetail.FullName,
                    Supervisor = leaveDetail.Supervisor,
                    Company = leaveDetail.Company,
                };
                leaveSummaryDtos.Add(leaveSummaryDto);
            }

            //return Ok(leaveSummaryDtos.OrderBy(leave => leave.Days).Reverse());
            return Ok(leaveSummaryDtos.OrderBy(leave => leave.EmployeeId).Reverse());
        }

        [HttpGet("GetLeaveSummaryBySupervisor/{SupervisorId}")]

        public async Task<ActionResult<IEnumerable<LeaveSummaryDto>>> GetLeaveSummaryBySupervisor(int SupervisorId)
        {
            /*if (this._hRDbContext.employees == null || this._hRDbContext.leaves == null)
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

                    ).Where(l=>l.Supervisor == SupervisorId).ToList();

            var leaveSummaryDtos = new List<LeaveSummaryDto>();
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
                leaveSummaryDtos.Add(leaveSummaryDto);
            }

            return Ok(leaveSummaryDtos.OrderBy(leave => leave.Days).Reverse());*/
            if (this._hRDbContext.employees == null || this._hRDbContext.leaves == null)
            {
                return NotFound();
            }

            //var leaveDetails = await _hRDbContext.leaves.Where(l => l.EmployeeId == EmployeeId).ToListAsync();
            var leaves = await _hRDbContext.leaves.ToListAsync();
            //var leaveDetails = await _hRDbContext.leaves.ToListAsync();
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

            var leaveSummaryDtos = new List<LeaveSummaryDto>();
            foreach (var leaveDetail in leaveDetails.GroupBy(e => e.EmployeeId).Select(e => e.First()))
            {
                if (leaveDetail.Supervisor == SupervisorId)
                {
                    //decimal days = leaveDetail.Days;
                    var leaveSummaryDto = new LeaveSummaryDto()
                    {
                        EmployeeId = leaveDetail.EmployeeId,
                        Days = leaveDetails.Where(employeedid => employeedid.EmployeeId == leaveDetail.EmployeeId).Sum(l => l.Days),
                        FullName = leaveDetail.FullName,
                        Supervisor = leaveDetail.Supervisor,
                    };
                    leaveSummaryDtos.Add(leaveSummaryDto);
                }
            }

            return Ok(leaveSummaryDtos.OrderBy(leave => leave.Days).Reverse());
        }

        [HttpGet("GetLeaveSummaryByEmployee/{employeeId}")]

        public async Task<ActionResult<IEnumerable<LeaveSummaryDto>>> GetLeaveSummaryByEmployee(int employeeId)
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
                                }

                    ).Where(e => e.EmployeeId == employeeId).ToList();


            //Get employee Position Id
            var employee0 = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
            var positionId = employee0.PossitionId;

            //Get reports to position of that position
            var position = await _hRDbContext.position.FirstOrDefaultAsync(p => p.Id == positionId);
            var reportsToPosition = Convert.ToInt32(position.ReportsToPossion);

            var employee2 = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.PossitionId == reportsToPosition);

            

            var leaveSummaryDtos = new List<LeaveSummaryDto>();
            foreach (var leaveDetail in leaveDetails.GroupBy(e => e.EmployeeId).Select(e => e.First()))
            {
                //decimal days = leaveDetail.Days;
                var leaveSummaryDto = new LeaveSummaryDto()
                {
                    EmployeeId = leaveDetail.EmployeeId,
                    Days = leaveDetails.Where(employeedid => employeedid.EmployeeId == leaveDetail.EmployeeId).Sum(l => l.Days),
                    FullName = leaveDetail.FullName,
                    Supervisor = employee2.EmployeeId
            };
                leaveSummaryDtos.Add(leaveSummaryDto);
            }

            return Ok(leaveSummaryDtos);
        }

        [HttpPost]
        public async Task<ServiceResponse<Leave>>AddLeave(Leave newLeave)
        {
            ServiceResponse<Leave> response = new ServiceResponse<Leave>();

            try
            {

                if (_hRDbContext.leaves != null)
                {
                    _hRDbContext.leaves.Add(newLeave);
  
                    await _hRDbContext.SaveChangesAsync();

                    //Send notification email
                    try
                    {
                        var supervisor = await _hRDbContext.profiles.FirstOrDefaultAsync(e => e.EmployeeId == newLeave.SupervisorId);

                        if (supervisor != null)
                        {
                            MailMessage mail = new MailMessage("notifications@dahabshiil.org", supervisor.Email);
                            mail.CC.Add("abdulaziz.oday@dahabshiil.com");


                            SmtpClient client = new SmtpClient();
                            client.Port = 587;
                            client.DeliveryMethod = SmtpDeliveryMethod.Network;
                            client.Credentials = new NetworkCredential("notifications@dahabshiil.org", "@Dahab0@01@A");
                            client.EnableSsl = true;
                            client.Host = "smtp.office365.com";
                            client.TargetName = "STARTTLS/smtp.office365.com";
                            mail.Subject = "Leave Request";
                            //Get employee full name
                            var employee = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.EmployeeId == newLeave.EmployeeId);
                            //Get supervisor name
                            var superv = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.EmployeeId == newLeave.SupervisorId);


                            //HTML email begin
                            mail.Body = "<table align='center' style='margin:0 auto;background:#fefefe;border-collapse:collapse;border-spacing:0;float:none;padding:0;text-align:center;vertical-align:top;width:600px'>\r\n " +
                                "<tbody>\r\n        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n      " +
                                "<td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n   " +
                                "<table align='center' style='margin:0 auto;background:#fff;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px'>\r\n             " +
                                "<tbody>\r\n      " +
                                "<tr style='padding:0;text-align:left;vertical-align:top'>\r\n               " +
                                "<td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n            " +
                                "<table style='border-collapse:collapse;border-spacing:0;display:table;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                " +
                                "<tbody>\r\n                  " +
                                "<tr style='padding:0;text-align:left;vertical-align:top'>\r\n                   " +
                                "<th align='center' style='margin:0 auto;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;width:608px'>\r\n                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                    <tbody>\r\n                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left'>\r\n                                                                <a href='https://www.dahabprocurement.com' style='margin:0;color:#575dc4;font-family: Open Sans ,Arial,sans-serif;font-weight:400;line-height:1.8;padding:0;text-align:left;text-decoration:none' target='_blank' data-saferedirecturl='https://www.google.com/url?hl=en&amp;q=https://account.dahabshiil.com&amp;source=gmail&amp;ust=1646299277134000&amp;usg=AOvVaw1uFS-e7ZzDVTXZ7c3kgL4p'>\r\n                                                                    <img src='https://www.dahabtechnology.com/images/Dahabshiil.jpeg' style='border:none;clear:both;display:block;margin:25px auto;max-width:150px;outline:0;text-decoration:none;width:auto' width='600' alt=''>\r\n                                                                </a>\r\n                                                            </th>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0!important;text-align:left;width:0'></th>\r\n                                                        </tr>\r\n                                                    </tbody>\r\n                                                </table>\r\n                                            </th>\r\n                                        </tr>\r\n                                    </tbody>\r\n                                </table>\r\n                            </td>\r\n                        </tr>\r\n                    </tbody>\r\n                </table>\r\n                <table align='center' style='margin:0 auto;background:#fefefe;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px'>\r\n                    <td>\r\n                " +
                                "<div>\r\n           " +
                                "<p style='text-align:left'>Dear " + superv.FullName + ", <br /><span style='color:#1e4987'><span style='font-family:Arial,Helvetica,sans-serif'><strong><span style='font-size:18px'>" + employee.FullName + "</span></strong></span></span></p>\r\n                            <p>\r\n                                <span style='color:#1e4987'>\r\n                                    <span style='font-family:Arial,Helvetica,sans-serif; font-size:14px;'>\r\n   " +
                                "has requested " + System.Math.Abs(Convert.ToInt32(newLeave.Days)) + " days leave, starting from " +
                                Convert.ToDateTime(newLeave.StartDate).ToShortDateString() + "<br />" +
                                "<strong> Reason: " + newLeave.Comment + " </strong><br /><br />" +
                                "Login <a href = 'hr.dahabtechnology.com'> here </a> to take action " +
                            "<!--, please see more details about the travel in <a href='{Link}' style='color: #509e2fff'>here</a>-->.\r\n                     " +
                            "</span>\r\n                                </span>\r\n                            </p>\r\n                            <p>\r\n                                <span style='color:#1e4987'>\r\n                                    <span style='font-family: Arial,Helvetica,sans-serif; font-size: 14px;'>\r\n                                        if you didn't request this leave, please contact the admin.!\r\n                                    </span>\r\n                                </span>\r\n                            </p>\r\n                            <p>\r\n                                <span style='color:#1e4987'>\r\n                                    <span style='font-family: Arial,Helvetica,sans-serif; font-size: 14px;'>\r\n                                        Regards,<br>\r\n                                        Dahabshiil HR Team\r\n                                    </span>\r\n                                </span>\r\n                            </p>\r\n                        </div>\r\n                    </td>\r\n                </table>\r\n                <table style='margin:0 auto;background:#f7f9fc;background-color:#fff;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px' align='center'>\r\n                    <tbody>\r\n                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                            <td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                <table style='border-collapse:collapse;border-spacing:0;display:table;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                    <tbody>\r\n                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                            <th style='margin:0 auto;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0 16px;text-align:left;width:584px'>\r\n                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                    <tbody>\r\n                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left'>\r\n                                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                                    <tbody>\r\n                                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                            <td height='10px' style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:10px;font-weight:400;line-height:10px;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                                                            </td>\r\n                                                                        </tr>\r\n                                                                    </tbody>\r\n                                                                </table>\r\n                                                                <center style='min-width:552px;width:100%'>\r\n                                                                    <table align='center' style='margin:0 auto;border-collapse:collapse;border-spacing:0;float:none;padding:0;text-align:center;vertical-align:top;width:auto!important'>\r\n                                                                        <tbody>\r\n                                                                            <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                                <td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                                                                    <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                                                        <tbody>\r\n                                                                                            <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                                                <th style='margin:0 auto;color:#6a7785;float:none;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:10px;text-align:center'>\r\n                                                                                                    <a href='https://travel.dahabshiil.com' style='margin:0;color:#575dc4;font-family: Open Sans ,Arial,sans-serif;font-weight:400;line-height:1.8;padding:0;text-align:left;text-decoration:none' target='_blank' >\r\n                                                                                                        <small style='color:#1e4987;font-size:70%'>\r\n                                                                                                          \r\n                                                                                                        </small>\r\n                                                                                                    </a>\r\n                                                                                                </th>\r\n                                                                                                <th style='margin:0 auto;color:#6a7785;float:none;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:10px;text-align:center'>\r\n                                                                                              \r\n                                                                                                        <small style='color:#1e4987;font-size:70%'>\r\n                                                                                                        \r\n                                                                                                        </small>\r\n                                                                                                    </a>\r\n                                                                                                </th>\r\n                                                                                            </tr>\r\n                                                                                        </tbody>\r\n                                                                                    </table>\r\n                                                                                </td>\r\n                                                                            </tr>\r\n                                                                        </tbody>\r\n                                                                    </table>\r\n                                                                </center>\r\n                                                                <p style='margin:0 0 5px;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:center'>\r\n                                                                    <small style='color:#cacaca;font-size:70%'>\r\n                                                                        You received this e-mail because you have Dahabshiil account associated with this e-mail address.\r\n                                                                        If you haven't received this account, please contact us at\r\n                                                                        <a href='mailto:abdulaziz.oday@dahabshiil.com' target='_blank'>abdulaziz.oday@dahabshiil.com</a>\r\n                                                                    </small>\r\n                                                                </p>\r\n                                                                <p style='margin:0 0 5px;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:center'>\r\n                                                                    <small style='color:#cacaca;font-size:70%'>\r\n                                                                        Dahabshiil Group | © 2023 Dahabshiil Group.\r\n                                                                        All Rights Reserved\r\n                                                                    </small>\r\n                                                                </p>\r\n                                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                                    <tbody>\r\n                                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                            <td height='5px' style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:5px;font-weight:400;line-height:5px;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                                                            </td>\r\n                                                                        </tr>\r\n                                                                    </tbody>\r\n                                                                </table>\r\n                                                            </th>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0!important;text-align:left;width:0'></th>\r\n                                                        </tr>\r\n                                                    </tbody>\r\n                                                </table>\r\n                                            </th>\r\n                                        </tr>\r\n                                    </tbody>\r\n                                </table>\r\n                            </td>\r\n                        </tr>\r\n                    </tbody>\r\n                </table>\r\n            </td>\r\n        </tr>\r\n    </tbody>\r\n</table>";


                            mail.IsBodyHtml = true;
                            if (newLeave.LeaveEntryType != LeaveEntryTypeClass.Direct && newLeave.LeaveEntryType != LeaveEntryTypeClass.Generated)
                            {
                                client.Send(mail);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //return BadRequest(ex.Message);
                        response.Success = false;
                        response.Message = ex.Message;
                    }

                    response.Data = newLeave;
                }
                else
                {
                    response.Success = false;
                    response.Message = "Leave not added";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }

        [HttpPut]
        public async Task<ServiceResponse<Leave>> UpdateLeave(Leave updatedLeave)
        {
            ServiceResponse<Leave> response = new ServiceResponse<Leave>();

            try
            {
                var leave = await _hRDbContext.leaves.FirstOrDefaultAsync(l => l.Id == updatedLeave.Id);


                if (leave != null)
                {
                    leave.EmployeeId = updatedLeave.EmployeeId;
                    leave.Days = updatedLeave.Days;
                    leave.LeaveType = updatedLeave.LeaveType;
                    leave.Comment = updatedLeave.Comment;
                    leave.CreatedDate = updatedLeave.CreatedDate;
                    leave.StartDate = updatedLeave.StartDate;
                    leave.EndDate = updatedLeave.EndDate;
                    leave.Status = updatedLeave.Status;
                    leave.CreatedBy = updatedLeave.CreatedBy;
                    leave.ModifiedBy = updatedLeave.ModifiedBy;
                    leave.ModifiedDate = updatedLeave.ModifiedDate;

                    await _hRDbContext.SaveChangesAsync();

                    response.Data = leave;
                    response.Message = "Leave updated";
                }
                else
                {
                    response.Success = false;
                    response.Message = "Leave not found";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPut("Approve/{id}")]
        public async Task<ServiceResponse<Leave>> ApproveLeave(int id)
        {
            ServiceResponse<Leave> response = new ServiceResponse<Leave>();

            try
            {
                var leave = await _hRDbContext.leaves.FirstOrDefaultAsync(l => l.Id == id);
                leave.Status = "Approved by line manager";
                _hRDbContext.SaveChanges();
                response.Data= leave;

                //Send notification email to HR
                try
                {
                    MailMessage mail = new MailMessage("notifications@dahabshiil.org", "mohamed.carey@dahabshiil.com");


                    SmtpClient client = new SmtpClient();
                    client.Port = 587;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.Credentials = new NetworkCredential("notifications@dahabshiil.org", "@Dahab0@01@A");
                    client.EnableSsl = true;
                    client.Host = "smtp.office365.com";
                    client.TargetName = "STARTTLS/smtp.office365.com";
                    mail.Subject = "Leave Record";
                        //Get employee full name
                        var employee = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.EmployeeId == leave.EmployeeId);
                    //Get supervisor name
                    var employeeS = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.EmployeeId == leave.SupervisorId);
                    /*mail.Body = "<h3>" + employee.FullName + "</h3>";
                        mail.Body += "Has requested " + System.Math.Abs(Convert.ToInt32(leave.Days)) + " days leave, starting from ";
                        mail.Body += Convert.ToDateTime(leave.StartDate).ToShortDateString();
                        mail.Body += "<br/>";
                        mail.Body += "<strong> Reason: " + leave.Comment + " </strong><br /><br />";
                    mail.Body += "This leave is approved by <strong>" + employeeS.FullName + "</strong> <br />";
                        mail.Body += "f";
                    mail.Body += "<br/><br/>";
                    mail.Body += "W: www.dahabshiil.com <br/>";
                    mail.Body += "26 June <br/>";
                    mail.Body += "Hargeisa <br/>";*/

                    //HTML email begin
                    mail.Body = "<table align='center' style='margin:0 auto;background:#fefefe;border-collapse:collapse;border-spacing:0;float:none;padding:0;text-align:center;vertical-align:top;width:600px'>\r\n " +
                        "<tbody>\r\n        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n      " +
                        "<td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n   " +
                        "<table align='center' style='margin:0 auto;background:#fff;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px'>\r\n             " +
                        "<tbody>\r\n      " +
                        "<tr style='padding:0;text-align:left;vertical-align:top'>\r\n               " +
                        "<td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n            " +
                        "<table style='border-collapse:collapse;border-spacing:0;display:table;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                " +
                        "<tbody>\r\n                  " +
                        "<tr style='padding:0;text-align:left;vertical-align:top'>\r\n                   " +
                        "<th align='center' style='margin:0 auto;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;width:608px'>\r\n                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                    <tbody>\r\n                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left'>\r\n                                                                <a href='https://www.dahabprocurement.com' style='margin:0;color:#575dc4;font-family: Open Sans ,Arial,sans-serif;font-weight:400;line-height:1.8;padding:0;text-align:left;text-decoration:none' target='_blank' data-saferedirecturl='https://www.google.com/url?hl=en&amp;q=https://account.dahabshiil.com&amp;source=gmail&amp;ust=1646299277134000&amp;usg=AOvVaw1uFS-e7ZzDVTXZ7c3kgL4p'>\r\n                                                                    <img src='https://www.dahabtechnology.com/images/Dahabshiil.jpeg' style='border:none;clear:both;display:block;margin:25px auto;max-width:150px;outline:0;text-decoration:none;width:auto' width='600' alt=''>\r\n                                                                </a>\r\n                                                            </th>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0!important;text-align:left;width:0'></th>\r\n                                                        </tr>\r\n                                                    </tbody>\r\n                                                </table>\r\n                                            </th>\r\n                                        </tr>\r\n                                    </tbody>\r\n                                </table>\r\n                            </td>\r\n                        </tr>\r\n                    </tbody>\r\n                </table>\r\n                <table align='center' style='margin:0 auto;background:#fefefe;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px'>\r\n                    <td>\r\n                " +
                        "<div>\r\n           " +
                        "<p style='text-align:left'>Dear HR, <br /><span style='color:#1e4987'><span style='font-family:Arial,Helvetica,sans-serif'><strong><span style='font-size:18px'>" + employee.FullName + "</span></strong></span></span></p>\r\n                            <p>\r\n                                <span style='color:#1e4987'>\r\n                                    <span style='font-family:Arial,Helvetica,sans-serif; font-size:14px;'>\r\n   " +
                        "has requested " + System.Math.Abs(Convert.ToInt32(leave.Days)) + " days leave, starting from " +
                        Convert.ToDateTime(leave.StartDate).ToShortDateString() + "<br />" +
                        "<strong> Reason: " + leave.Comment + " </strong><br /><br />" +
                        "This leave is approved by <strong>" + employeeS.FullName + "</strong> <br /><br />" +
                        "Login <a href = 'leaves.dahabshiil.com/v2'> here </a> to take action " + 
                    "<!--, please see more details about the travel in <a href='{Link}' style='color: #509e2fff'>here</a>-->.\r\n                     " +
                    "</span>\r\n                                </span>\r\n                            </p>\r\n                            <p>\r\n                                <span style='color:#1e4987'>\r\n                                    <span style='font-family: Arial,Helvetica,sans-serif; font-size: 14px;'>\r\n                                        if you didn't request this leave, please contact the admin.!\r\n                                    </span>\r\n                                </span>\r\n                            </p>\r\n                            <p>\r\n                                <span style='color:#1e4987'>\r\n                                    <span style='font-family: Arial,Helvetica,sans-serif; font-size: 14px;'>\r\n                                        Regards,<br>\r\n                                        Dahabshiil HR Team\r\n                                    </span>\r\n                                </span>\r\n                            </p>\r\n                        </div>\r\n                    </td>\r\n                </table>\r\n                <table style='margin:0 auto;background:#f7f9fc;background-color:#fff;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px' align='center'>\r\n                    <tbody>\r\n                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                            <td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                <table style='border-collapse:collapse;border-spacing:0;display:table;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                    <tbody>\r\n                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                            <th style='margin:0 auto;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0 16px;text-align:left;width:584px'>\r\n                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                    <tbody>\r\n                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left'>\r\n                                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                                    <tbody>\r\n                                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                            <td height='10px' style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:10px;font-weight:400;line-height:10px;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                                                            </td>\r\n                                                                        </tr>\r\n                                                                    </tbody>\r\n                                                                </table>\r\n                                                                <center style='min-width:552px;width:100%'>\r\n                                                                    <table align='center' style='margin:0 auto;border-collapse:collapse;border-spacing:0;float:none;padding:0;text-align:center;vertical-align:top;width:auto!important'>\r\n                                                                        <tbody>\r\n                                                                            <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                                <td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                                                                    <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                                                        <tbody>\r\n                                                                                            <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                                                <th style='margin:0 auto;color:#6a7785;float:none;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:10px;text-align:center'>\r\n                                                                                                    <a href='https://travel.dahabshiil.com' style='margin:0;color:#575dc4;font-family: Open Sans ,Arial,sans-serif;font-weight:400;line-height:1.8;padding:0;text-align:left;text-decoration:none' target='_blank' >\r\n                                                                                                        <small style='color:#1e4987;font-size:70%'>\r\n                                                                                                          \r\n                                                                                                        </small>\r\n                                                                                                    </a>\r\n                                                                                                </th>\r\n                                                                                                <th style='margin:0 auto;color:#6a7785;float:none;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:10px;text-align:center'>\r\n                                                                                              \r\n                                                                                                        <small style='color:#1e4987;font-size:70%'>\r\n                                                                                                        \r\n                                                                                                        </small>\r\n                                                                                                    </a>\r\n                                                                                                </th>\r\n                                                                                            </tr>\r\n                                                                                        </tbody>\r\n                                                                                    </table>\r\n                                                                                </td>\r\n                                                                            </tr>\r\n                                                                        </tbody>\r\n                                                                    </table>\r\n                                                                </center>\r\n                                                                <p style='margin:0 0 5px;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:center'>\r\n                                                                    <small style='color:#cacaca;font-size:70%'>\r\n                                                                        You received this e-mail because you have Dahabshiil account associated with this e-mail address.\r\n                                                                        If you haven't received this account, please contact us at\r\n                                                                        <a href='mailto:abdulaziz.oday@dahabshiil.com' target='_blank'>abdulaziz.oday@dahabshiil.com</a>\r\n                                                                    </small>\r\n                                                                </p>\r\n                                                                <p style='margin:0 0 5px;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:center'>\r\n                                                                    <small style='color:#cacaca;font-size:70%'>\r\n                                                                        Dahabshiil Group | © 2023 Dahabshiil Group.\r\n                                                                        All Rights Reserved\r\n                                                                    </small>\r\n                                                                </p>\r\n                                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                                    <tbody>\r\n                                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                            <td height='5px' style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:5px;font-weight:400;line-height:5px;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                                                            </td>\r\n                                                                        </tr>\r\n                                                                    </tbody>\r\n                                                                </table>\r\n                                                            </th>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0!important;text-align:left;width:0'></th>\r\n                                                        </tr>\r\n                                                    </tbody>\r\n                                                </table>\r\n                                            </th>\r\n                                        </tr>\r\n                                    </tbody>\r\n                                </table>\r\n                            </td>\r\n                        </tr>\r\n                    </tbody>\r\n                </table>\r\n            </td>\r\n        </tr>\r\n    </tbody>\r\n</table>";


                    //HTML email end

                    mail.IsBodyHtml = true;
                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    //return BadRequest(ex.Message);
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }

        [HttpPut("ApproveHR/{leaveid}")]
        public async Task<ServiceResponse<Leave>> ApproveHRLeave(int leaveid)
        {
            ServiceResponse<Leave> response = new ServiceResponse<Leave>();

            try
            {
                var leave = await _hRDbContext.leaves.FirstOrDefaultAsync(l => l.Id == leaveid);
                var profile = await _hRDbContext.profiles.FirstOrDefaultAsync(p => p.EmployeeId == leave.EmployeeId);
                string emailto = profile.Email;
                leave.Status = "Active";
                _hRDbContext.SaveChanges();
                response.Data = leave;

                //Send notification email to HR
                try
                {
                    MailMessage mail = new MailMessage("notifications@dahabshiil.org", emailto);


                    SmtpClient client = new SmtpClient();
                    client.Port = 587;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.Credentials = new NetworkCredential("notifications@dahabshiil.org", "@Dahab0@01@A");
                    client.EnableSsl = true;
                    client.Host = "smtp.office365.com";
                    client.TargetName = "STARTTLS/smtp.office365.com";
                    mail.Subject = "Leave Approved";
                    //Get employee full name
                    var employee = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.EmployeeId == leave.EmployeeId);
                    //Get supervisor name
                    var employeeS = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.EmployeeId == leave.SupervisorId);
                    /*mail.Body = "<h3>" + employee.FullName + "</h3>";
                    mail.Body += "your " + System.Math.Abs(Convert.ToInt32(leave.Days)) + " days leave, starting from ";
                    mail.Body += Convert.ToDateTime(leave.StartDate).ToShortDateString();
                    mail.Body += "<br/>";
                    mail.Body += "<strong> Reason: " + leave.Comment + " </strong><br /><br />";
                    mail.Body += "is <strong>approved</strong><br />";
                    mail.Body += "Login <a href='leaves.dahabshiil.com/v2'>here</a> to take action";
                    mail.Body += "<br/><br/>";
                    mail.Body += "W: www.dahabshiil.com <br/>";
                    mail.Body += "26 June <br/>";
                    mail.Body += "Hargeisa <br/>";*/

                    //HTML email begin
                    mail.Body += "<table align='center' style='margin:0 auto;background:#fefefe;border-collapse:collapse;border-spacing:0;float:none;padding:0;text-align:center;vertical-align:top;width:600px'>\r\n " +
                        "<tbody>\r\n        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n      " +   
                        "<td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n   " +
                        "<table align='center' style='margin:0 auto;background:#fff;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px'>\r\n             " +
                        "<tbody>\r\n      " +                  
                        "<tr style='padding:0;text-align:left;vertical-align:top'>\r\n               " +
                        "<td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n            " +                    
                        "<table style='border-collapse:collapse;border-spacing:0;display:table;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                " +                    
                        "<tbody>\r\n                  " +                      
                        "<tr style='padding:0;text-align:left;vertical-align:top'>\r\n                   " +                         
                        "<th align='center' style='margin:0 auto;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;width:608px'>\r\n                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                    <tbody>\r\n                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left'>\r\n                                                                <a href='https://www.dahabprocurement.com' style='margin:0;color:#575dc4;font-family: Open Sans ,Arial,sans-serif;font-weight:400;line-height:1.8;padding:0;text-align:left;text-decoration:none' target='_blank' data-saferedirecturl='https://www.google.com/url?hl=en&amp;q=https://account.dahabshiil.com&amp;source=gmail&amp;ust=1646299277134000&amp;usg=AOvVaw1uFS-e7ZzDVTXZ7c3kgL4p'>\r\n                                                                    <img src='https://www.dahabtechnology.com/images/Dahabshiil.jpeg' style='border:none;clear:both;display:block;margin:25px auto;max-width:150px;outline:0;text-decoration:none;width:auto' width='600' alt=''>\r\n                                                                </a>\r\n                                                            </th>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0!important;text-align:left;width:0'></th>\r\n                                                        </tr>\r\n                                                    </tbody>\r\n                                                </table>\r\n                                            </th>\r\n                                        </tr>\r\n                                    </tbody>\r\n                                </table>\r\n                            </td>\r\n                        </tr>\r\n                    </tbody>\r\n                </table>\r\n                <table align='center' style='margin:0 auto;background:#fefefe;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px'>\r\n                    <td>\r\n                " +
                        "<div>\r\n           " +                 
                        "<p style='text-align:left'><span style='color:#1e4987'><span style='font-family:Arial,Helvetica,sans-serif'><strong><span style='font-size:18px'>Dear "+employee.FullName+",</span></strong></span></span></p>\r\n                            <p>\r\n                                <span style='color:#1e4987'>\r\n                                    <span style='font-family:Arial,Helvetica,sans-serif; font-size:14px;'>\r\n   " +
                        "your " + System.Math.Abs(Convert.ToInt32(leave.Days)) + " days leave, starting from " +
                        Convert.ToDateTime(leave.StartDate).ToShortDateString() + "<br />" +
                        "<strong> Reason: " + leave.Comment + " </strong><br /><br />" +
                        "is <strong>approved</strong>" +
                    "<!--, please see more details about the travel in <a href='{Link}' style='color: #509e2fff'>here</a>-->.\r\n                     " +
                    "</span>\r\n                                </span>\r\n                            </p>\r\n                            <p>\r\n                                <span style='color:#1e4987'>\r\n                                    <span style='font-family: Arial,Helvetica,sans-serif; font-size: 14px;'>\r\n                                        if you didn't request this leave, please contact the admin.!\r\n                                    </span>\r\n                                </span>\r\n                            </p>\r\n                            <p>\r\n                                <span style='color:#1e4987'>\r\n                                    <span style='font-family: Arial,Helvetica,sans-serif; font-size: 14px;'>\r\n                                        Regards,<br>\r\n                                        Dahabshiil HR Team\r\n                                    </span>\r\n                                </span>\r\n                            </p>\r\n                        </div>\r\n                    </td>\r\n                </table>\r\n                <table style='margin:0 auto;background:#f7f9fc;background-color:#fff;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px' align='center'>\r\n                    <tbody>\r\n                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                            <td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                <table style='border-collapse:collapse;border-spacing:0;display:table;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                    <tbody>\r\n                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                            <th style='margin:0 auto;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0 16px;text-align:left;width:584px'>\r\n                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                    <tbody>\r\n                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left'>\r\n                                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                                    <tbody>\r\n                                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                            <td height='10px' style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:10px;font-weight:400;line-height:10px;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                                                            </td>\r\n                                                                        </tr>\r\n                                                                    </tbody>\r\n                                                                </table>\r\n                                                                <center style='min-width:552px;width:100%'>\r\n                                                                    <table align='center' style='margin:0 auto;border-collapse:collapse;border-spacing:0;float:none;padding:0;text-align:center;vertical-align:top;width:auto!important'>\r\n                                                                        <tbody>\r\n                                                                            <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                                <td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                                                                    <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                                                        <tbody>\r\n                                                                                            <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                                                <th style='margin:0 auto;color:#6a7785;float:none;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:10px;text-align:center'>\r\n                                                                                                    <a href='https://travel.dahabshiil.com' style='margin:0;color:#575dc4;font-family: Open Sans ,Arial,sans-serif;font-weight:400;line-height:1.8;padding:0;text-align:left;text-decoration:none' target='_blank' >\r\n                                                                                                        <small style='color:#1e4987;font-size:70%'>\r\n                                                                                                          \r\n                                                                                                        </small>\r\n                                                                                                    </a>\r\n                                                                                                </th>\r\n                                                                                                <th style='margin:0 auto;color:#6a7785;float:none;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:10px;text-align:center'>\r\n                                                                                              \r\n                                                                                                        <small style='color:#1e4987;font-size:70%'>\r\n                                                                                                        \r\n                                                                                                        </small>\r\n                                                                                                    </a>\r\n                                                                                                </th>\r\n                                                                                            </tr>\r\n                                                                                        </tbody>\r\n                                                                                    </table>\r\n                                                                                </td>\r\n                                                                            </tr>\r\n                                                                        </tbody>\r\n                                                                    </table>\r\n                                                                </center>\r\n                                                                <p style='margin:0 0 5px;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:center'>\r\n                                                                    <small style='color:#cacaca;font-size:70%'>\r\n                                                                        You received this e-mail because you have Dahabshiil account associated with this e-mail address.\r\n                                                                        If you haven't received this account, please contact us at\r\n                                                                        <a href='mailto:abdulaziz.oday@dahabshiil.com' target='_blank'>abdulaziz.oday@dahabshiil.com</a>\r\n                                                                    </small>\r\n                                                                </p>\r\n                                                                <p style='margin:0 0 5px;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:center'>\r\n                                                                    <small style='color:#cacaca;font-size:70%'>\r\n                                                                        Dahabshiil Group | © 2023 Dahabshiil Group.\r\n                                                                        All Rights Reserved\r\n                                                                    </small>\r\n                                                                </p>\r\n                                                                <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n                                                                    <tbody>\r\n                                                                        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n                                                                            <td height='5px' style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:5px;font-weight:400;line-height:5px;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n                                                                            </td>\r\n                                                                        </tr>\r\n                                                                    </tbody>\r\n                                                                </table>\r\n                                                            </th>\r\n                                                            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0!important;text-align:left;width:0'></th>\r\n                                                        </tr>\r\n                                                    </tbody>\r\n                                                </table>\r\n                                            </th>\r\n                                        </tr>\r\n                                    </tbody>\r\n                                </table>\r\n                            </td>\r\n                        </tr>\r\n                    </tbody>\r\n                </table>\r\n            </td>\r\n        </tr>\r\n    </tbody>\r\n</table>";


                    //HTML email end

                    mail.IsBodyHtml = true;
                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    //return BadRequest(ex.Message);
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }

        [HttpPut("Reject/{id}")]
        public async Task<ServiceResponse<Leave>> RejectLeave(int id)
        {
            ServiceResponse<Leave> response = new ServiceResponse<Leave>();

            try
            {
                var leave = await _hRDbContext.leaves.FirstOrDefaultAsync(l => l.Id == id);
                var employ = await _hRDbContext.profiles.FirstOrDefaultAsync(e => e.EmployeeId == leave.EmployeeId);
                leave.Status = "Rejected";
                _hRDbContext.SaveChanges();
                response.Data = leave;

                //Send notification email to HR
                try
                {
                    MailMessage mail = new MailMessage("notifications@dahabshiil.org", employ.Email);


                    SmtpClient client = new SmtpClient();
                    client.Port = 587;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.Credentials = new NetworkCredential("notifications@dahabshiil.org", "@Dahab0@01@A");
                    client.EnableSsl = true;
                    client.Host = "smtp.office365.com";
                    client.TargetName = "STARTTLS/smtp.office365.com";
                    mail.Subject = "Leave Rejected";
                    //Get employee full name
                    var employee = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.EmployeeId == leave.EmployeeId);
                    //Get supervisor name
                    var employeeS = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.EmployeeId == leave.SupervisorId);
                    mail.Body = "<h3>" + employee.FullName + "</h3>";
                    mail.Body += "Your " + System.Math.Abs(Convert.ToInt32(leave.Days)) + " days leave is <strong>REJECTED</strong>";
                    mail.Body += "<br/>";
                    mail.Body += "This leave is rejected by <strong>" + employeeS.FullName + "</strong> <br />";
                    mail.Body += "<br/><br/>";
                    mail.Body += "W: www.dahabshiil.com <br/>";
                    mail.Body += "26 June <br/>";
                    mail.Body += "Hargeisa <br/>";

                    mail.IsBodyHtml = true;
                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    //return BadRequest(ex.Message);
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }

        [HttpDelete("delete/{leaveId}")]
        public async Task<ServiceResponse<Leave>> deleteLeave(int leaveId)
        {
            ServiceResponse<Leave> response = new ServiceResponse<Leave>();

            try
            {
                var leave = await _hRDbContext.leaves.FirstOrDefaultAsync(l => l.Id == leaveId);


                if (leave != null)
                {
                    _hRDbContext.Remove(leave);

                    await _hRDbContext.SaveChangesAsync();

                    response.Data = leave;
                    response.Success = true;
                    response.Message = "Leave deleted";
                }
                else
                {
                    response.Success = false;
                    response.Message = "Leave not found";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }

        //[HttpPost]
        //public async Task<ServiceResponse<Leave>> SyncLeaveBalanceFromOldSystem(Leave newLeave)
        //{
        //    ServiceResponse<Leave> response = new ServiceResponse<Leave>();

        //    try
        //    {

        //        if (_hRDbContext.leaves != null)
        //        {
        //            _hRDbContext.leaves.Add(newLeave);

        //            await _hRDbContext.SaveChangesAsync();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Success = false;
        //        response.Message = ex.Message;
        //    }

        //    return response;
        //}


        //[HttpPost("SyncLeaveBalance")]
        //public async Task<IActionResult> SyncLeaveBalanceFromOldSystem()
        //{
        //    //return Ok("oki");
            
        //}

        [HttpPost("GetMostRecentLeaves")]
        public async Task<IActionResult> GetMostRecentLeaves()
        {
            try
            {
                // Clear existing records
                var existingRecords = _hRDbContext.employeeBalanceFromJsons.ToList();
                _hRDbContext.employeeBalanceFromJsons.RemoveRange(existingRecords);

                string url = "https://leaves.dahabshiil.com/providecurrbal.php";
                using (HttpClient httpClient = new HttpClient())
                {
                    string json = await httpClient.GetStringAsync(url);

                    json = json.Trim();

                    //Deserialize the JSON array into a list of EmployeeBalanceFromJson objects
                    var employees = JsonConvert.DeserializeObject<List<EmployeeBalanceFromJson>>(json);

                    //Access and use the employee data
                    List<EmployeeBalanceFromJson> employeeDataList = new List<EmployeeBalanceFromJson>();



                    foreach (var employee in employees)
                    {
                        // Store the data in the EmployeeBalanceFromJson model
                        if (employee != null)
                        {
                            var profile = _hRDbContext.profiles.FirstOrDefault(p => p.Cellphone == employee.Phone);
                            int EmployeeId = 0;
                            if (profile != null)
                            {
                                EmployeeId = profile.EmployeeId;
                            }
                            EmployeeBalanceFromJson employeeData = new EmployeeBalanceFromJson
                            {
                                FullName = employee.FullName,
                                EmployeeId = EmployeeId,
                                Phone = employee.Phone,
                                Job_Title = employee.Job_Title,
                                Company = employee.Company,
                                Hire_Date = employee.Hire_Date,
                                Balance = employee.Balance,
                                Comment = DateTime.Now.ToShortDateString()
                            };

                            employeeDataList.Add(employeeData);
                            // Save the employeeData to the database
                            _hRDbContext.employeeBalanceFromJsons.Add(employeeData);
                        }
                    }

                    try
                    {
                        await _hRDbContext.SaveChangesAsync();
                        //return Ok(employeeDataList);
                    }
                    catch (Exception ex)
                    {
                        return BadRequest($"Error saving entity changes: {ex.InnerException?.Message}");
                    }

                    //Return OK result with the fetched data
                    //return Ok(employeeDataList);
                    //return Ok("Haye");
                }
            }
            catch (Exception e)
            {
                // Handle exception if needed
                //return StatusCode(StatusCodes.Status500InternalServerError);
                //return BadRequest(e.Message);
            }


            var mostRecentLeaves = _hRDbContext.leaves
                .Where(l => l.Status == "Generated")
                .GroupBy(l => l.EmployeeId)
                .Select(g => g.OrderByDescending(l => l.CreatedDate).FirstOrDefault())
                .ToList();

            var affectedRows = 0;

            //Update the Days column in the Leave entity based on matching rows in the employeeBalanceFromJsons entity and store the edited Leave entity
            foreach (var leave in mostRecentLeaves)
            {
                var matchingBalance = _hRDbContext.employeeBalanceFromJsons
                    .FirstOrDefault(b => b.EmployeeId == leave.EmployeeId);

                if (matchingBalance != null)
                {
                    leave.Days = matchingBalance.Balance; // Update the Days column with the matching balance value
                    leave.Comment = "Sync Balance, " + DateTime.Now.ToShortDateString();

                    _hRDbContext.leaves.Update(leave); // Mark the Leave entity as modified

                    affectedRows++;
                }
            }

            _hRDbContext.SaveChanges(); // Save the changes to the database
            // Do something with the mostRecentLeaves, such as returning them as JSON
            return Ok("Affected rows " + affectedRows);
        }

    }

}
 
using Data.Models.Dto;
using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Dtoconverstion;
using EmployeeManagement.Migrations;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileBasic profileRepository;
        private readonly IEmployee employeeRepository;
        private readonly HRDbContext _hRDbContext;

        public ProfileController(IProfileBasic profileRepository, IEmployee employeeRepository, HRDbContext hRDbContext)
        {
            this.profileRepository = profileRepository;
            this.employeeRepository = employeeRepository;
            _hRDbContext = hRDbContext;
        }


        [HttpPost]
        public async Task<ActionResult<Profile>> Adddepartment(Profile profile)
        {
            try
            {
                if (profile == null)
                {
                    return BadRequest();
                }
                else
                {
                    //Check if employee with slightly different name but with the same email address or same phone number exists
                    var duplicate = await this._hRDbContext.profiles
                        .Where(p => p.Email == profile.Email || p.Cellphone == profile.Cellphone)
                        .ToListAsync();

                    if (duplicate.Any())
                    {
                        // This profile is a duplicate
                        // Delete corresponding employee and return error
                        var employeeToRemove = await this._hRDbContext.employees
                            .FirstOrDefaultAsync(e => e.EmployeeId == profile.EmployeeId);

                        if (employeeToRemove != null)
                        {
                            try
                            {
                                this._hRDbContext.employees.Remove(employeeToRemove);
                                await this._hRDbContext.SaveChangesAsync();
                                return BadRequest("Duplicate Entry");
                            }
                            catch (DbUpdateException)
                            {
                                // Handle the database error
                                return StatusCode(StatusCodes.Status500InternalServerError, "Database error occurred while deleting the duplicate employee.");
                            }
                        }
                    }

                    var res = await this.profileRepository.FindProfile(profile.Id);
                    if (res != null)
                    {
                        return BadRequest("Duplicate Entery");
                    }

                    else
                    {
                        var result = await this.profileRepository.AddProfile(profile);

                        if (result == null)
                        {
                            throw new Exception("Some thing went wrong when attempting to add new employee ");
                        }

                        int employeeId = profile.EmployeeId;
                        string email = profile.Email;
                        string password = "123456";
                        string phone = profile.Cellphone;
                        string role = "Employee";
                        Users user = new Users()
                        {
                            email = email,
                            password = password,
                            type = role,
                            phone = phone,
                            defaultPassword = true
                        };
                        await _hRDbContext.users.AddAsync(user);
                        await _hRDbContext.SaveChangesAsync();

                        //Initialize leave, to do so, you will also need to know who is the supervisor of this person

                        //Getting supeervisorid of this person
                        //Get employee Position Id
                        var employee0 = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
                        var positionId = employee0.PossitionId;

                        //Get reports to position of that position
                        var position = await _hRDbContext.position.FirstOrDefaultAsync(p => p.Id == positionId);
                        var reportsToPosition = Convert.ToInt32(position.ReportsToPossion);

                        var employee2 = await _hRDbContext.employees.FirstOrDefaultAsync(e => e.PossitionId == reportsToPosition);
                        //End of getting suppervisorid of this person

                        if(employee2 == null)
                        {
                            return BadRequest("The employee does not have a line manager. Can not create an employee without a manager");
                        }

                        Leave leave = new Leave()
                        {
                            EmployeeId = profile.EmployeeId,
                            LeaveType = LeaveTypeClass.Annual,
                            Days = 0,
                            Comment = "Starting balance",
                            CreatedBy = 0,
                            SupervisorId = employee2.EmployeeId,
                            LeaveEntryType = LeaveEntryTypeClass.Generated,
                            Status = "Generated"
                        };
                        await _hRDbContext.leaves.AddAsync(leave);
                        await _hRDbContext.SaveChangesAsync();

                        return Ok(result);

                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        [HttpGet("{id:int}")]

        public async Task<ActionResult<IEnumerable<Profile>>> GetOneProfile(int id)
        {
            try
            {
                var profile = await this.profileRepository.FindProfile(id);

                if (profile == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(profile);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }



        [HttpGet]

        public async Task<ActionResult<IEnumerable<Profile>>> Profiles()
        {
            try
            {
                var profiles = await this.profileRepository.Profile();

                if (profiles== null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(profiles);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpPut]


        public async Task<ActionResult<Profile>> Updateprofile(Profile profile)
        {
            try
            {
                return await this.profileRepository.UpdateProfile(profile);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Profile>> Deleteprofile(int id)
        {
            try
            {
                return await this.profileRepository.DeleteProfile(id);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error Deleting  data");
            }
        }


    }
}

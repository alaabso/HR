using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Data.Models.Dto;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class employeeController : ControllerBase
    {
        private readonly IEmployee employeeRepository;
        private readonly HRDbContext hRDbContext;

        public employeeController(IEmployee employeeRepository, HRDbContext hRDbContext)
        {
           this.employeeRepository = employeeRepository;
            this.hRDbContext = hRDbContext;
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> Adddepartment(Employee employee)
        {
            try
            {
                if (employee == null)
                {
                    return BadRequest("No content");
                }
                else
                {
                    var res = await this.employeeRepository.FindEmployee(employee.EmployeeId);
                    if (res != null)
                    {
                        return BadRequest("Duplicate Entery");
                    }

                    else
                    {
                        var result = await this.employeeRepository.AddEmployee(employee);
                        var resultPosition = await this.hRDbContext.position.FindAsync(employee.PossitionId);
                        resultPosition.isFilled = true;
                        this.hRDbContext.SaveChanges();


                        if (result == null)
                        {
                            throw new Exception("Some thing went wrong when attempting to add new employee ");
                        }

                        return Ok(result);

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

        }


        [HttpGet]

        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            try
            {
                var employees = await this.employeeRepository.employees();

                if (employees == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(employees.OrderBy(e=>e.EmployeeId).Reverse());
                }

            }
            catch (Exception)
            {
                throw;
            }

        }


        [HttpGet("Company")]

        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesByCompany(int id)
        {
            try
            {
                var company = this.hRDbContext.companies.Find(id);
                var employees = await this.hRDbContext.employees.Where(e=>e.Company == company.Name).ToListAsync();

                if (employees == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(employees.OrderBy(e => e.EmployeeId).Reverse());
                }

            }
            catch (Exception)
            {

                throw;
            }

        }


        [HttpGet("WithoutProfiles")]

        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesWithoutProfilesByCompany(int id)
        {
            try
            {
                var company = this.hRDbContext.companies.Find(id);
                var employees = await this.hRDbContext.employees
                    .Where(e => e.Company == company.Name)
                    .ToListAsync();
                var profileEmployeeIds = await this.hRDbContext.profiles
                    .Select(p => p.EmployeeId)
                    .ToListAsync();

                employees = employees.Where(e => !profileEmployeeIds.Contains(e.EmployeeId)).ToList();

                if (employees == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(employees);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpGet("EmployeeShortInfo")]

        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesShortInfo()
        {
            try
            {
                var employees = await this.hRDbContext.employees.ToListAsync();
                var positions = await this.hRDbContext.position.ToListAsync();
                var departments = await this.hRDbContext.departments.ToListAsync();

                var employeeShortInfoList = await (from emp in this.hRDbContext.employees
                                                   join pos in this.hRDbContext.position on emp.PossitionId equals pos.Id
                                                   join dep in this.hRDbContext.departments on pos.DepartmentId equals dep.Id
                                                   select new EmployeeShortInfoDto
                                                   {
                                                       EmployeeId = emp.EmployeeId,
                                                       FullName = emp.FullName,
                                                       Possition = pos.Description,
                                                       Department = dep.DepName,
                                                       Company = emp.Company
                                                   }).ToListAsync();

                if (!employeeShortInfoList.Any())
                {
                    return NotFound();
                }

                return Ok(employeeShortInfoList);

            }
            catch (Exception)
            {
                throw;
            }

        }


        [HttpGet("{id:int}")]

        public async Task<ActionResult<IEnumerable<Employee>>> GetOneEmployee(int id)
        {
            try
            {
                var employee = await this.employeeRepository.FindEmployee(id);

                if (employee == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(employee);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpPut]


        public async Task<ActionResult<Employee>> Updateemployee(Employee employee)
        {
            try
            {
                var posistionId = employee.PossitionId;
                //Update positionid to filled
                var position = await this.hRDbContext.position.FindAsync(posistionId);
                if (position != null)
                {
                    position.isFilled = true;
                    this.hRDbContext.SaveChanges();
                }
                return await this.employeeRepository.UpdateEmployee(employee);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }




        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Employee>> Deleteemployee(int id)
        {
            try
            {
                var employee = await this.hRDbContext.employees.FindAsync(id);
                if (employee != null)
                {
                    //Free position
                    var position = await this.hRDbContext.position.FindAsync(employee.PossitionId);
                    if (position != null)
                    {
                        position.isFilled = false;
                    }

                    //Remove profile
                    var profile = await this.hRDbContext.profiles.FindAsync(employee.EmployeeId);
                    if (profile != null)
                    {
                        //Remove user
                        var user = await this.hRDbContext.users.FindAsync(profile.Email);
                        if (user != null)
                        {
                            this.hRDbContext.users.Remove(user);
                        }
                        //Then remove the profile
                        this.hRDbContext.profiles.Remove(profile);
                    }

                    //Remove leave
                    var leaves = await this.hRDbContext.profiles.Where(l=>l.EmployeeId == employee.EmployeeId).ToListAsync();
                    if (leaves.Any())
                    {
                        this.hRDbContext.profiles.RemoveRange(leaves);
                    }

                    await this.hRDbContext.SaveChangesAsync();
                }



                return await this.employeeRepository.DeleteEmployee(id);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }

    }
}

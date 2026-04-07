using Data.Models.Entities;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartment departmentRepository;

        public DepartmentController(IDepartment departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }


        [HttpPost]
        public async Task<ActionResult<Departments>> Adddepartment(Departments department)
        {
            try
            {
                if (department == null)
                {
                    return BadRequest();
                }
                else
                {
                    var res = await this.departmentRepository.FindDepartment(department.DepName);
                    if (res != null)
                    {
                        return BadRequest("Duplicate Entery");
                    }

                    else
                    {
                        var result = await this.departmentRepository.AddDepartment(department);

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

        public async Task<ActionResult<IEnumerable<Departments>>> Departments()
        {
            try
            {
                var departments = await this.departmentRepository.departments();

                if (departments== null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(departments);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpPut]


        public async Task<ActionResult<Departments>> Updatedepartment(Departments department)
        {
            try
            {
                return await this.departmentRepository.UpdateDepartment(department);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Departments>> Deletedepartment(int id)
        {
            try
            {
                return await  this.departmentRepository.DeleteDepartment(id);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }




    }
}

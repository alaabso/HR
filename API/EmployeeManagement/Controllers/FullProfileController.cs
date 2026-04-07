using Data.Models.Dto;
using EmployeeManagement.Dtoconverstion;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FullProfileController : ControllerBase
    {
        private readonly IProfileBasic profileRepository;
        private readonly IEmployee employeeRepository;

        public FullProfileController(IProfileBasic profileRepository, IEmployee employeeRepository)
        {
            this.profileRepository = profileRepository;
            this.employeeRepository = employeeRepository;
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<ProfileDto>>> FullProfile()
        {
            try
            {
                var profiles = await this.profileRepository.Profile();

                var employees = await this.employeeRepository.employees();




                if (profiles == null || employees == null)
                {
                    return NotFound();
                }
                else
                {
                    var ProfileDto = employees.ConvertToDto(profiles);

                    return Ok(ProfileDto);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProfileDto>> OneProfile(int id)
        {
            try
            {
                

                var employees = await this.employeeRepository.FindEmployee(id);




                if ( employees == null)
                {
                    return NotFound();
                }
                else
                {
                    var profiles = await this.profileRepository.FindProfile(employees.EmployeeId);
                    var ProfileDto = employees.ConvertToDto(profiles);

                    return Ok(ProfileDto);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }


    }
}

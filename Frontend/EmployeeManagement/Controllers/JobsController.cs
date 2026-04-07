using Data.Models.Entities;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IJob jobsRepository;

        public JobsController(IJob JobsRepository )
        {
            jobsRepository = JobsRepository;
        }


        [HttpPost]
        public async Task<ActionResult<Job>> Addjob(Job job)
        {
            try
            {
                if (job == null)
                {
                    return BadRequest();
                }
                else
                {
                    var res = await this.jobsRepository.FindJob(job.Id);
                    if (res != null)
                    {
                        return BadRequest("Duplicate Entery");
                    }

                    else
                    {
                        var result = await this.jobsRepository.AddJob(job);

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

        public async Task<ActionResult<IEnumerable<Job>>> jobs()
        {
            try
            {
                var titles = await this.jobsRepository.Jobs();

                if (titles == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(titles);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpPut]


        public async Task<ActionResult<Job>> Updatejobs(Job job)
        {
            try
            {
                return await this.jobsRepository.UpdateJob(job);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }


        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Job>> Deletejob(int id)
        {
            try
            {
                return await this.jobsRepository.DeleteJob(id);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }





    }
}

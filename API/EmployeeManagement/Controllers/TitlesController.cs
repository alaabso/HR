using Data.Models.Entities;
using EmployeeManagement.Repositories;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TitlesController : ControllerBase
    {
        private readonly ITitles titlesRepository;

        public TitlesController(ITitles titlesRepository)
        {
            this.titlesRepository = titlesRepository;
        }

        [HttpPost]
        public async Task<ActionResult<Titles>> Addtitle(Titles title)
        {
            try
            {
                if (title == null)
                {
                    return BadRequest();
                }
                else
                {
                    var res = await this.titlesRepository.FindTitle(title.id);
                    if (res != null)
                    {
                        return BadRequest("Duplicate Entery");
                    }

                    else
                    {
                        var result = await this.titlesRepository.Addtitle(title);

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

        public async Task<ActionResult<IEnumerable<Titles>>> Titles()
        {
            try
            {
                var titles = await this.titlesRepository.Titles();

                if (titles == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(titles.OrderBy(t=>t.id).Reverse());
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

    [HttpPut]

   
        public async Task<ActionResult<Titles>> Updatetitle(Titles title)
        {
            try
            {
                return await this.titlesRepository.UpdateTitle(title);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }


        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Titles>> Deletetitle(int id)
        {
            try
            {
                return await this.titlesRepository.DeleteTitle(id);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }





    }
}

using Data.Models.Entities;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingController : ControllerBase
    {
        private readonly Ibuilding buildingRepository;

        public BuildingController(Ibuilding buildingRepository)
        {
            this.buildingRepository = buildingRepository;
        }


        [HttpPost]
        public async Task<ActionResult<Buildings>> Adddepartment(Buildings buildings)
        {
            try
            {
                if (buildings == null)
                {
                    return BadRequest("No content");
                }
                else
                {
                    var res = await this.buildingRepository.FindBuilding(buildings.Id);
                    if (res != null)
                    {
                        return BadRequest("Duplicate Entery");
                    }

                    else
                    {
                        var result = await this.buildingRepository.AddBuilding(buildings);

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

        public async Task<ActionResult<IEnumerable<Buildings>>> Buildings()
        {
            try
            {
                var buildings = await this.buildingRepository.buildings();

                if (buildings == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(buildings.OrderBy(b => b.Id).Reverse());
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpPut]


        public async Task<ActionResult<Buildings>> Updatebuilding(Buildings buildings)
        {
            try
            {
                return await this.buildingRepository.UpdateBuilding(buildings);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }




        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Buildings>> Deletebuilding(int id)
        {
            try
            {
                return await this.buildingRepository.DeleteBuilding(id);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }

    }
}

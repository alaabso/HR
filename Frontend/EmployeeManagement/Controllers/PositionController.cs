using Data.Models.Entities;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionController : ControllerBase
    {
        private readonly IPosition positionRepository;

        public PositionController(IPosition positionRepository)
        {
            this.positionRepository = positionRepository;
        }




        [HttpPost]
        public async Task<ActionResult<Position>> Addposition(Position position)
        {
            try
            {
                if (position == null)
                {
                    return BadRequest();
                }
                else
                {
                    var res = await this.positionRepository.FindPosition(position.Id);
                    if (res != null)
                    {
                        return BadRequest("Duplicate Entery");
                    }

                    else
                    {
                        var result = await this.positionRepository.AddPossition(position);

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

        public async Task<ActionResult<IEnumerable<Position>>> Positions()
        {
            try
            {
                var positions = await this.positionRepository.Positions();

                if (positions == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(positions);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpPut]


        public async Task<ActionResult<Position>> Updateposition(Position position)
        {
            try
            {
                return await this.positionRepository.UpdatePosition(position);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }


        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Position>> Deletepostion(int id)
        {
            try
            {
                return await this.positionRepository.DeletePosition(id);
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }




    }
}

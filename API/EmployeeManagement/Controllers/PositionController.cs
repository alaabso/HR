using Data.Models.Dto;
using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Dtoconverstion;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionController : ControllerBase
    {
        private readonly IPosition positionRepository;
        private readonly IDepartment departmentRepository;
        private readonly IJob jobRepository;
        private readonly HRDbContext hRDbContext;

        public PositionController(IPosition positionRepository,IDepartment departmentRepository,IJob jobRepository, HRDbContext hRDbContext)
        {
            this.positionRepository = positionRepository;
            this.departmentRepository = departmentRepository;
            this.jobRepository = jobRepository;
            this.hRDbContext = hRDbContext;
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

        public async Task<ActionResult<IEnumerable<PositionsDto>>> Positions()
        {
            try
            {
                var positions = await this.positionRepository.Positions();

              var jobs = await this.jobRepository.Jobs();

                var dep = await this.departmentRepository.departments();


                if (positions == null || jobs == null || dep==null)
                {
                    return NotFound();
                }
                else
                {
                   
                    var PossitionDto = positions.ConvertToDto(dep,jobs);

                    return Ok(PossitionDto.OrderBy(p => p.Id).Reverse());
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpGet("All")]

        public async Task<ActionResult<IEnumerable<PositionsDto>>> PositionsAll()
        {
            try
            {
                var positions = await this.hRDbContext.position.ToListAsync();

                //var positions = await this.positionRepository.Positions();

                var jobs = await this.jobRepository.Jobs();

                var dep = await this.departmentRepository.departments();


                if (positions == null || jobs == null || dep == null)
                {
                    return NotFound();
                }
                else
                {

                    var PossitionDto = positions.ConvertToDto(dep, jobs);

                    return Ok(PossitionDto.OrderBy(p=>p.Id).Reverse());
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

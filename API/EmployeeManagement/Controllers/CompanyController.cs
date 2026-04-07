using Data.Models.Dto;
using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly HRDbContext _hRDbContext;
        public CompanyController(HRDbContext hRDbContext)
        {
            this._hRDbContext = hRDbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LeaveDetailsDto>>> GetAllCompanies()
        {
            var companies = await this._hRDbContext.companies.OrderBy(c => c.Id).Reverse().ToListAsync();
            return Ok(companies);
            
        }

        [HttpPost]
        public async Task<ActionResult<Company>> AddCompany(Company company)
        {
            try
            {
                if (company == null)
                {
                    return BadRequest("No content");
                }
                else
                {
                    _hRDbContext.companies.Add(company);
                    _hRDbContext.SaveChanges();
                     return Ok(company);
                }
            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpPut]
        public async Task<ActionResult<Company>> UpdateCompany(Company company)
        {
            try
            {
                var id = company.Id;
                var comp = await _hRDbContext.companies.FindAsync(id);
                if (comp != null)
                {
                    comp.Name = company.Name;
                    _hRDbContext.SaveChanges();
                }
                return comp;
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating data");
            }
        }




        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Company>> DeleteCompany(int id)
        {
            try
            {
                var comp = await _hRDbContext.companies.FindAsync(id);
                _hRDbContext.companies.Remove(comp);
                _hRDbContext.SaveChanges();
                return comp;
            }
            catch (Exception)
            {

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error deleting data");
            }
        }


    }
}

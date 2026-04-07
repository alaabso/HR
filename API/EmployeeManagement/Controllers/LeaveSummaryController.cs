using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveSummaryController : ControllerBase
    {
        private readonly ILeaveSummary leaveSummary;
        public LeaveSummaryController(ILeaveSummary leaveSummary)
        {
            this.leaveSummary = leaveSummary;
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContentDto>>> GetContent()
    {
        try
        {
            var contents = await this.contentRepository.GetContents();
            var contentCategories = await this.contentRepository.GetCategories();
            var users = await this.contentRepository.GetUsers();



            if (contents == null || contentCategories == null || users == null)
            {
                return NotFound();
            }
            else
            {
                //Add extension method to join data for the 3 entities
                var contentsDto = contents.ConvertToDto(contentCategories, users);
                return Ok(contentsDto);
            }
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Error retreiving news");
        }
    }

}

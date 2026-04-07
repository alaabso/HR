using EmployeeManagement.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountsController : ControllerBase
    {
        private readonly HRDbContext _hRDbContext;
        public CountsController(HRDbContext hRDbContext)
        {
            this._hRDbContext = hRDbContext;
        }

        [HttpGet("Companies")]
        public async Task<ActionResult<int>> Companies()
        {
            return _hRDbContext.companies.Count();
        }
        
    }
}

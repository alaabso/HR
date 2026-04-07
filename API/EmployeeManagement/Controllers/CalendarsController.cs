using Data.Models.Entities;
using EmployeeManagement.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalendarsController : ControllerBase
    {
        private readonly HRDbContext hRDbContext;
        public CalendarsController(HRDbContext hRDbContext)
        {
            this.hRDbContext = hRDbContext;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Calendars>>> GetCalendars()
        {
            if (this.hRDbContext.calendars == null)
            {
                return NotFound();
            }
            return await this.hRDbContext.calendars.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Calendars>> GetCalendar(int id)
        {
            if (this.hRDbContext.calendars == null)
            {
                return NotFound();
            }
            var calendar = await this.hRDbContext.calendars.FindAsync(id);
            if(calendar == null)
            {
                return NotFound();
            }
            return calendar;
        }

        [HttpPost]
        public async Task<ActionResult<Calendars>> PostCalendar(Calendars calendar)
        {
            this.hRDbContext.Add(calendar);
            await this.hRDbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCalendars), new {id = calendar.Id}, calendar);
        }

        [HttpPut]
        public async Task<ActionResult<Calendars>> PutCalendar(int id, Calendars calendar)
        {
            if(id != calendar.Id)
            {
                return BadRequest();
            }
            this.hRDbContext.Entry(calendar).State = EntityState.Modified;
            try
            {
                await this.hRDbContext.SaveChangesAsync();
            } catch (DbUpdateConcurrencyException)
            {
                if(!CalendarAvailable(id))
                {
                    return NotFound();
                } else
                {
                    throw;
                }
            }
            return Ok();
        }
        private bool CalendarAvailable(int id)
        {
            return (this.hRDbContext.calendars?.Any(x => x.Id == id)).GetValueOrDefault();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Calendars>> DeleteCalendar(int id)
        {
            if (this.hRDbContext.calendars == null)
            {
                return NotFound();
            }
            var calendar = await this.hRDbContext.calendars.FindAsync(id);
            if (calendar == null)
            {
                return NotFound();
            }
            this.hRDbContext.calendars.Remove(calendar);
            await this.hRDbContext.SaveChangesAsync();
            return Ok();
        }
    }
}

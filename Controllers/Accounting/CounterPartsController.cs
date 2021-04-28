using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancesApi.Data;
using FinancesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace FinancesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public partial class CounterPartsController : ControllerBase
    {
        private readonly Context _context;

        public CounterPartsController(Context context)
        {
            _context = context;
        }

        // GET: api/CounterParts
        [HttpGet]
        //[Authorize(Roles = "Auxiliar,Administrador")]
        public async Task<ActionResult<IEnumerable<CounterPart>>> GetCounterPart()
        {
            return await _context.CounterPart.ToListAsync();
        }

        // GET: api/CounterParts/5
        [HttpGet("{id}")]
        //[Authorize(Roles = "Auxiliar,Administrador")]
        public async Task<ActionResult<CounterPart>> GetCounterPart(string id)
        {
            var counterPart = await _context.CounterPart.FindAsync(id);

            if (counterPart == null)
            {
                return NotFound();
            }

            return counterPart;
        }

        // PUT: api/CounterParts/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCounterPart(string id, CounterPart counterPart)
        {
            if (id != counterPart.Id)
            {
                return BadRequest();
            }

            _context.Entry(counterPart).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CounterPartExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/CounterParts
        [HttpPost]
        //[Authorize(Roles = "Administrador")]
        public async Task<ActionResult<CounterPart>> PostCounterPart(CounterPart counterPart)
        {
            _context.CounterPart.Add(counterPart);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (CounterPartExists(counterPart.Id))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetCounterPart", new { id = counterPart.Id }, counterPart);
        }

        // DELETE: api/CounterParts/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<CounterPart>> DeleteCounterPart(string id)
        {
            var counterPart = await _context.CounterPart.FindAsync(id);
            if (counterPart == null)
            {
                return NotFound();
            }

            _context.CounterPart.Remove(counterPart);
            await _context.SaveChangesAsync();

            return counterPart;
        }

        private bool CounterPartExists(string id)
        {
            return _context.CounterPart.Any(e => e.Id == id);
        }
    }
}

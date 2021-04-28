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
    public partial class RucsController : ControllerBase
    {
        private readonly Context _context;

        public RucsController(Context context)
        {
            _context = context;
        }

        // GET: api/Rucs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rucs>>> GetRucs()
        {
            return await _context.Rucs.ToListAsync();
        }

        // GET: api/Rucs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Rucs>> GetRucs(string id)
        {
            var rucs = await _context.Rucs.FindAsync(id);

            if (rucs == null)
            {
                return NotFound();
            }

            return rucs;
        }

        // PUT: api/Rucs/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRucs(string id, Rucs rucs)
        {
            if (id != rucs.Id)
            {
                return BadRequest();
            }

            _context.Entry(rucs).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RucsExists(id))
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

        // POST: api/Rucs
        [HttpPost]
        public async Task<ActionResult<Rucs>> PostRucs(Rucs rucs)
        {
            _context.Rucs.Add(rucs);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (RucsExists(rucs.Id))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetRucs", new { id = rucs.Id }, rucs);
        }

        // DELETE: api/Rucs/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Rucs>> DeleteRucs(string id)
        {
            var rucs = await _context.Rucs.FindAsync(id);
            if (rucs == null)
            {
                return NotFound();
            }

            _context.Rucs.Remove(rucs);
            await _context.SaveChangesAsync();

            return rucs;
        }

        private bool RucsExists(string id)
        {
            return _context.Rucs.Any(e => e.Id == id);
        }
    }
}

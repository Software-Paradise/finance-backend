using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancesApi.Data;
using FinancesApi.Models;

namespace FinancesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommercesController : ControllerBase
    {
        private readonly Context _context;

        public CommercesController(Context context)
        {
            _context = context;
        }

        // GET: api/Commerces
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Commerce>>> Getcommerce()
        {
            return await _context.commerce.ToListAsync();
        }

        // GET: api/Commerces/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Commerce>> GetCommerce(int id)
        {
            var commerce = await _context.commerce.FindAsync(id);

            if (commerce == null)
            {
                return NotFound();
            }

            return commerce;
        }

        // PUT: api/Commerces/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCommerce(int id, Commerce commerce)
        {
            if (id != commerce.Id)
            {
                return BadRequest();
            }

            _context.Entry(commerce).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CommerceExists(id))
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

        // POST: api/Commerces
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPost]
        public async Task<ActionResult<Commerce>> PostCommerce(Commerce commerce)
        {
            _context.commerce.Add(commerce);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCommerce", new { id = commerce.Id }, commerce);
        }

        // DELETE: api/Commerces/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Commerce>> DeleteCommerce(int id)
        {
            var commerce = await _context.commerce.FindAsync(id);
            if (commerce == null)
            {
                return NotFound();
            }

            _context.commerce.Remove(commerce);
            await _context.SaveChangesAsync();

            return commerce;
        }

        private bool CommerceExists(int id)
        {
            return _context.commerce.Any(e => e.Id == id);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancesApi.Data;
using FinancesApi.Models;
using Microsoft.AspNetCore.Server.HttpSys;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace FinancesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public partial class AccountantsController : ControllerBase
    {
        private readonly Context _context;

        public AccountantsController(Context context)
        {
            _context = context;
        }

        // GET: api/Accountants
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Accountant>>> GetAccountant()
        {
            return await _context.Accountant.ToListAsync();
        }

        // GET: api/Accountants/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Accountant>> GetAccountant(string id)
        {
            var accountant = await _context.Accountant.FindAsync(id);

            if (accountant == null)
            {
                return NotFound();
            }

            return accountant;
        }

        // PUT: api/Accountants/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAccountant(string id, Accountant accountant)
        {
            if (id != accountant.Id)
            {
                return BadRequest();
            }

            _context.Entry(accountant).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AccountantExists(id))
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

        // POST: api/Accountants
        [HttpPost]
        public async Task<ActionResult<Accountant>> PostAccountant(Accountant accountant)
        {
            _context.Accountant.Add(accountant);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (AccountantExists(accountant.Id))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetAccountant", new { id = accountant.Id }, accountant);
        }

        // DELETE: api/Accountants/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Accountant>> DeleteAccountant(string id)
        {
            var accountant = await _context.Accountant.FindAsync(id);
            if (accountant == null)
            {
                return NotFound();
            }

            _context.Accountant.Remove(accountant);
            await _context.SaveChangesAsync();

            return accountant;
        }

        private bool AccountantExists(string id)
        {
            return _context.Accountant.Any(e => e.Id == id);
        }
    }
}

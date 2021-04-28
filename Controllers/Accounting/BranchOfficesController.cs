using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancesApi.Data;
using FinancesApi.Models;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace FinancesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public partial class BranchOfficesController : ControllerBase
    {
        private readonly Context _context;

        public BranchOfficesController(Context context)
        {
            _context = context;
        }

        // GET: api/BranchOffices
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BranchOffice>>> GetBranchOffice()
        {
            return await _context.BranchOffice.ToListAsync();
        }

        // GET: api/BranchOffices/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BranchOffice>> GetBranchOffice(int id)
        {
            var branchOffice = await _context.BranchOffice.FindAsync(id);

            if (branchOffice == null)
            {
                return NotFound();
            }

            return branchOffice;
        }

        // PUT: api/BranchOffices/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBranchOffice(int id, BranchOffice branchOffice)
        {
            if (id != branchOffice.Id)
            {
                return BadRequest();
            }

            _context.Entry(branchOffice).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BranchOfficeExists(id))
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

        // POST: api/BranchOffices
        [HttpPost]
        public async Task<ActionResult<BranchOffice>> PostBranchOffice(BranchOffice branchOffice)
        {
            _context.BranchOffice.Add(branchOffice);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBranchOffice", new { id = branchOffice.Id }, branchOffice);
        }

        // DELETE: api/BranchOffices/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<BranchOffice>> DeleteBranchOffice(int id)
        {
            var branchOffice = await _context.BranchOffice.FindAsync(id);
            if (branchOffice == null)
            {
                return NotFound();
            }

            _context.BranchOffice.Remove(branchOffice);
            await _context.SaveChangesAsync();

            return branchOffice;
        }

        private bool BranchOfficeExists(int id)
        {
            return _context.BranchOffice.Any(e => e.Id == id);
        }
    }
}

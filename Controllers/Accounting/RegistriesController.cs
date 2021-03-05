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
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public partial class RegistriesController : ControllerBase
    {
        private readonly Context _context;

        public RegistriesController(Context context)
        {
            _context = context;
        }

        // GET: api/Registries
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Registry>>> GetRegistry()
        {
            return await _context.Registry.ToListAsync();
        }

        // GET: api/Registries/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Registry>> GetRegistry(int id)
        {
            var registry = await _context.Registry.FindAsync(id);

            if (registry == null)
            {
                return NotFound();
            }

            return registry;
        }

        // PUT: api/Registries/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRegistry(int id, Registry registry)
        {
            if (id != registry.Id)
            {
                return BadRequest();
            }

            _context.Entry(registry).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RegistryExists(id))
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

        // POST: api/Registries
        [HttpPost]
        public async Task<ActionResult<Registry>> PostRegistry(Registry registry)
        {
            _context.Registry.Add(registry);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRegistry", new { id = registry.Id }, registry);
        }

        // DELETE: api/Registries/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Registry>> DeleteRegistry(int id)
        {
            var registry = await _context.Registry.FindAsync(id);
            if (registry == null)
            {
                return NotFound();
            }

            _context.Registry.Remove(registry);
            await _context.SaveChangesAsync();

            return registry;
        }

        private bool RegistryExists(int id)
        {
            return _context.Registry.Any(e => e.Id == id);
        }
    }
}

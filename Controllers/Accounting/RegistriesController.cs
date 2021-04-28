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
using FinancesApi.Complements;

namespace FinancesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public partial class RegistriesController : ControllerBase
    {
        private readonly Context _context;

        public RegistriesController(Context context)
        {
            _context = context;
        }

        // GET: api/Registries
        [HttpGet]
        //[Authorize(Roles = "Auxiliar,Administrador")]
        public async Task<ActionResult<IEnumerable<Document>>> GetRegistry()
        {
            List<Document> lst = new List<Document>();
            var reg = await _context.Document.ToListAsync();

            foreach (Document documento in reg)
            {
                List<Registry> lstRegistries = _context.Registry.Where(x=> x.DocumentId == documento.Id).ToList();
                documento.Registries = lstRegistries;
                lst.Add(documento);
            }


            return lst;
        }

        // GET: api/Registries/5
        [HttpGet("{id}")]
        //[Authorize(Roles = "Auxiliar,Administrador")]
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
        public async Task<IActionResult> PutRegistry(string id,[FromBody] RegConection regConection)
        {

            var d = regConection.Document;
            var r = regConection.Registries;
            //Document r = new Document();
            regConection.Document.Id = id;
            if (!id.Equals(regConection.Document.Id))
            {
                return BadRequest();
            }

            _context.Document.Update(d);
            _context.Registry.UpdateRange(r);
            //_context.Entry(registry).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return Ok("Cambios realizados"); 
            }
            catch (DbUpdateConcurrencyException)
            {
                //if (!RegistryExists(id))
                //{
                    return NotFound();
                //}
                //else
                //{
                //    throw;
                //}
            }

            return NoContent();
        }

        // POST: api/Registries
        [HttpPost]
        //[Authorize(Roles = "Auxiliar,Administrador")]
        public async Task<ActionResult<RegConection>> PostRegistry([FromBody] RegConection r)
        {
            _context.Document.Add(r.Document);
            _context.Registry.AddRange(r.Registries);
            try
            {
                await _context.SaveChangesAsync();
                return Ok("Objeto creado con exito");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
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

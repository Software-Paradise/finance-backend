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
    public partial class DocumentsController : ControllerBase
    {
        private readonly Context _context;

        public DocumentsController(Context context)
        {
            _context = context;
        }

        // GET: api/Documents
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Document>>> GetDocument()
        //{
        //    return await _context.Document.ToListAsync();
        //}

        [HttpGet]
        public async Task<ActionResult<PaginacionGenerica<Document>>> GetDocument(
            string buscar,
            string orden = "Id",
            string Tipo_orden = "ASC",
            int pagina = 1,
            int registros = 15)
        {
            List<Document> _documents=_context.Document.ToList();
            PaginacionGenerica<Document> _paginacionDocuments;

            //paginacion
            int _TotalRegistros = 0;
            int _TotalPaginas = 0;
            _TotalRegistros = _documents.Count();
            _documents=_documents.Skip((pagina-1)*registros).Take(registros).ToList();
            _TotalPaginas = (int)Math.Ceiling((double)_TotalRegistros / registros);
            if (pagina > _TotalPaginas)
            {
                return BadRequest("Supero el numero maximo de paginas");
            }
            _paginacionDocuments = new PaginacionGenerica<Document>()
            {
                RegistrosPorPagina = registros,
                TotalRegistros = _TotalRegistros,
                TotalPaginas = _TotalPaginas,
                PaginaActual = pagina,
                BusquedaActual = buscar,
                OrdenActual = orden,
                TipoOrdenActual = Tipo_orden,
                Resultado = _documents
            };
            return _paginacionDocuments;
        }

        // GET: api/Documents/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Document>> GetDocument(string id)
        {
            var document = await _context.Document.FindAsync(id);

            if (document == null)
            {
                return NotFound();
            }

            return document;
        }

        // PUT: api/Documents/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDocument(string id, Document document)
        {
            if (id != document.Id)
            {
                return BadRequest();
            }

            _context.Entry(document).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DocumentExists(id))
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

        // POST: api/Documents
        [HttpPost]
        public async Task<ActionResult<Document>> PostDocument(Document document)
        {
            _context.Document.Add(document);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (DocumentExists(document.Id))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetDocument", new { id = document.Id }, document);
        }

        // DELETE: api/Documents/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Document>> DeleteDocument(string id)
        {
            var document = await _context.Document.FindAsync(id);
            if (document == null)
            {
                return NotFound();
            }

            _context.Document.Remove(document);
            await _context.SaveChangesAsync();

            return document;
        }

        private bool DocumentExists(string id)
        {
            return _context.Document.Any(e => e.Id == id);
        }
    }
}

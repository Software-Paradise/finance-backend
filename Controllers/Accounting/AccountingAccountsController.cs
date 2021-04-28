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
    public partial class AccountingAccountsController : ControllerBase
    {
        private readonly Context _context;

        public AccountingAccountsController(Context context)
        {
            _context = context;
        }

        // GET: api/AccountingAccounts
        //[HttpGet]
        ////[Authorize(Roles= "Auxiliar,Administrador")]
        //public async Task<ActionResult<IEnumerable<AccountingAccount>>> GetAccountingAcount()
        //{
        //    return await _context.AccountingAcount.OrderBy(q => q.Account).ToListAsync();
        //}

        [HttpGet]
        public async Task<ActionResult<PaginacionGenerica<AccountingAccount>>> GetAccountingAccount(
            string buscar,
            string orden="Id",
            string Tipo_orden="ASC",
            int pagina=1,
            int registros=15)
        {
            List<AccountingAccount> _accountingAccounts;
            PaginacionGenerica<AccountingAccount> _paginadorAccount;

            //filtro de busqueda
            _accountingAccounts = _context.AccountingAcount.ToList();
            if (!string.IsNullOrEmpty(buscar))
            {
                foreach(var item in buscar.Split(new char[] { ' ' },
                    StringSplitOptions.RemoveEmptyEntries))
                {
                    _accountingAccounts = _accountingAccounts.Where(x => x.Account.Contains(item) ||
                      x.Name.Contains(item)).ToList();
                }
            }

            //ordenar por columnas
            switch (orden)
            {
                //ordenar por ID
                case "Id":
                    if (Tipo_orden.ToLower() == "desc")
                    {
                        _accountingAccounts = _accountingAccounts.OrderByDescending(x => x.Id).ToList();
                    }
                    else if (Tipo_orden.ToLower()=="asc")
                    {
                        _accountingAccounts = _accountingAccounts.OrderBy(x => x.Id).ToList();
                    }
                    break;
                    //agregar mas columnas

                default:
                    if (Tipo_orden.ToLower() == "desc")
                    {
                        _accountingAccounts = _accountingAccounts.OrderByDescending(x => x.Id).ToList();
                    }
                    else if (Tipo_orden.ToLower() == "asc")
                    {
                        _accountingAccounts = _accountingAccounts.OrderBy(x => x.Id).ToList();
                    }
                    break;
            }
            //sistema de paginacion
            int _TotalRegistros = 0;
            int _TotalPaginas = 0;
            //numero total de registros
            _TotalRegistros = _accountingAccounts.Count();
            //obtener la pagina de registros de la tabla accountingaccount
            _accountingAccounts = _accountingAccounts.Skip((pagina - 1) * registros).Take(registros).ToList();
            //numero total de paginas
            _TotalPaginas = (int)Math.Ceiling((double)_TotalRegistros / registros);
            if (pagina > _TotalPaginas)
            {
                return BadRequest("Supero el numero maximo de paginas");
            }
            _paginadorAccount = new PaginacionGenerica<AccountingAccount>()
            {
                RegistrosPorPagina = registros,
                TotalRegistros = _TotalRegistros,
                TotalPaginas = _TotalPaginas,
                PaginaActual = pagina,
                BusquedaActual = buscar,
                OrdenActual = orden,
                TipoOrdenActual = Tipo_orden,
                Resultado = _accountingAccounts
            };
            return _paginadorAccount;
        }

        // GET: api/AccountingAccounts/5
       // [HttpGet("{id}")]
       ////[Authorize(Roles = "Auxiliar,Administrador")]
       // public async Task<ActionResult<AccountingAccount>> GetAccountingAccount(int id)
       // {
       //     var accountingAccount = await _context.AccountingAcount.FindAsync(id);

       //     if (accountingAccount == null)
       //     {
       //         return NotFound();
       //     }

       //     return accountingAccount;
       // }

        // PUT: api/AccountingAccounts/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAccountingAccount(int id, AccountingAccount accountingAccount)
        {
            if (id != accountingAccount.Id)
            {
                return BadRequest();
            }

            _context.Entry(accountingAccount).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AccountingAccountExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Ok();
        }

        // POST: api/AccountingAccounts
        [HttpPost]
        //[Authorize(Roles = "Administrador")]
        public async Task<ActionResult<AccountingAccount>> PostAccountingAccount(AccountingAccount accountingAccount)
        {
            _context.AccountingAcount.Add(accountingAccount);

            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAccountingAccount", new { id = accountingAccount.Id }, accountingAccount);
        }

        // DELETE: api/AccountingAccounts/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<AccountingAccount>> DeleteAccountingAccount(int id)
        {
            var accountingAccount = await _context.AccountingAcount.FindAsync(id);
            if (accountingAccount == null)
            {
                return NotFound();
            }

            _context.AccountingAcount.Remove(accountingAccount);
            await _context.SaveChangesAsync();

            return accountingAccount;
        }

        private bool AccountingAccountExists(int id)
        {
            return _context.AccountingAcount.Any(e => e.Id == id);
        }
    }
}

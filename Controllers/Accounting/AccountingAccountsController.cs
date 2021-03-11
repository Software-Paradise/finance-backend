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
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AccountingAccount>>> GetAccountingAcount()
        {
            return await _context.AccountingAcount.OrderBy(q => q.Account).ToListAsync();
        }

        // GET: api/AccountingAccounts/5
        [HttpGet("{id}")] 
        public async Task<ActionResult<AccountingAccount>> GetAccountingAccount(int id)
        {
            var accountingAccount = await _context.AccountingAcount.FindAsync(id);

            if (accountingAccount == null)
            {
                return NotFound();
            }

            return accountingAccount;
        }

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

            return NoContent();
        }

        // POST: api/AccountingAccounts
        [HttpPost]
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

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
using Microsoft.AspNetCore.Identity;
using FinancesApi.Complements;

namespace FinancesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public partial class CoinsController : ControllerBase
    {
        private readonly Context _context;
        private readonly UserManager<AplicationUser> _userManager;

        public CoinsController
        (
            Context context,
            UserManager<AplicationUser> userManager
        )
        {
            _userManager = userManager;
            _context = context;
        }

        // GET: api/Coins
        [HttpGet]
        //[Authorize(Roles="Accountant")]
        public async Task<ActionResult<IEnumerable<Coin>>> GetCoin()
        {
            //Conection conection = new Conection(_context);
            //string req = Request.Method.ToString();
            ////tienepermisos(_userManager.Users.First, "Coin", "GetCoin");
            //if (User.Identity.IsAuthenticated)
            //{
                
                //var us = _userManager.Users;
                //var rol = await _userManager.GetRolesAsync(us.First());
                //string role = rol.ToString();
                //if (rol.Count > 0)
                //{
                //    if (conection.Verification(role, req) == true)
                    //{
            return await _context.Coin.ToListAsync();
                //    }
                //}
            //}
            //return Unauthorized("The user has no permission to entry to this end point");
        }

        // GET: api/Coins/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Coin>> GetCoin(string id)
        {
            var coin = await _context.Coin.FindAsync(id);

            if (coin == null)
            {
                return NotFound();
            }

            return coin;
        }

        // PUT: api/Coins/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCoin(string id, Coin coin)
        {
            if (id != coin.Id)
            {
                return BadRequest();
            }

            _context.Entry(coin).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CoinExists(id))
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

        // POST: api/Coins
        [HttpPost]
        public async Task<ActionResult<Coin>> PostCoin(Coin coin)
        {
            _context.Coin.Add(coin);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (CoinExists(coin.Id))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetCoin", new { id = coin.Id }, coin);
        }

        // DELETE: api/Coins/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Coin>> DeleteCoin(string id)
        {
            var coin = await _context.Coin.FindAsync(id);
            if (coin == null)
            {
                return NotFound();
            }

            _context.Coin.Remove(coin);
            await _context.SaveChangesAsync();

            return coin;
        }

        private bool CoinExists(string id)
        {
            return _context.Coin.Any(e => e.Id == id);
        }
    }
}
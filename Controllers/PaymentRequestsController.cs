using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancesApi.Data;
using FinancesApi.Models.Accounting;

namespace FinancesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentRequestsController : ControllerBase
    {
        private readonly Context _context;

        public PaymentRequestsController(Context context)
        {
            _context = context;
        }

        // GET: api/PaymentRequests
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentRequest>>> GetPaymentRequest()
        {
            return await _context.PaymentRequest.ToListAsync();
        }

        // GET: api/PaymentRequests/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentRequest>> GetPaymentRequest(int id)
        {
            var paymentRequest = await _context.PaymentRequest.FindAsync(id);

            if (paymentRequest == null)
            {
                return NotFound();
            }

            return paymentRequest;
        }

        // PUT: api/PaymentRequests/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPaymentRequest(int id, PaymentRequest paymentRequest)
        {
            if (id != paymentRequest.Id)
            {
                return BadRequest();
            }

            _context.Entry(paymentRequest).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PaymentRequestExists(id))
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

        // POST: api/PaymentRequests
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPost]
        public async Task<ActionResult<PaymentRequest>> PostPaymentRequest(PaymentRequest paymentRequest)
        {
            _context.PaymentRequest.Add(paymentRequest);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPaymentRequest", new { id = paymentRequest.Id }, paymentRequest);
        }

        // DELETE: api/PaymentRequests/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<PaymentRequest>> DeletePaymentRequest(int id)
        {
            var paymentRequest = await _context.PaymentRequest.FindAsync(id);
            if (paymentRequest == null)
            {
                return NotFound();
            }

            _context.PaymentRequest.Remove(paymentRequest);
            await _context.SaveChangesAsync();

            return paymentRequest;
        }

        private bool PaymentRequestExists(int id)
        {
            return _context.PaymentRequest.Any(e => e.Id == id);
        }
    }
}

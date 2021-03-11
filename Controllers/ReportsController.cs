using FinancesApi.Data;
using FinancesApi.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FinancesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly Context _context;

        public ReportsController(Context context)
        {
            _context = context;
        }

        // GET: api/<ReportsController>
        [HttpGet]
        public IEnumerable<Reports> Get()
        {
            var cuentas = _context.AccountingAcount.Where(q=> q.Level <=3).OrderBy(q => q.Account).ToList();
            List<Reports> estadofinanciero = new List<Reports>();
            Filter Filter = new Filter(new DateTime(1999, 12, 31), new DateTime(1999, 12, 31));

            foreach (AccountingAccount cuenta in cuentas)
            {
                Reports cata = new Reports();
                cata.Value =  obtenervalor(cuenta, Filter);
                cata.Id = cuenta.Id;
                cata.Name = cuenta.Name;
                cata.Account = cuenta.Account;
                cata.Father = cuenta.FatherAccountId;
                cata.Level = cuenta.Level;
                estadofinanciero.Add(cata);
            }

            return estadofinanciero.OrderBy(q => q.Account);
        }


        [Route("Create")]
        [HttpPost]
        public IEnumerable<Reports> FinanceState([FromBody] Filter model)
        {
            var cuentas = _context.AccountingAcount.Where(q => q.Level <= 3).OrderBy(q => q.Account).ToList();
            List<Reports> estadofinanciero = new List<Reports>();

            foreach (AccountingAccount cuenta in cuentas)
            {
                Reports cata = new Reports();
                cata.Value = obtenervalor(cuenta,model);
                cata.Id = cuenta.Id;
                cata.Name = cuenta.Name;
                cata.Account = cuenta.Account;
                cata.Father = cuenta.FatherAccountId;
                cata.Level = cuenta.Level;
                estadofinanciero.Add(cata);
            }

            return estadofinanciero.OrderBy(q => q.Account);
        }

        private value obtenervalor(AccountingAccount cuenta, Filter fechas)
        {
            var valores = new value();
            valores.debe = (_context.Registry.Where(q => q.Account.Id == cuenta.Id).Where(q => q.Value >= 0).Select(q => q.Value)).Sum();
            valores.haber = (_context.Registry.Where(q => q.Account.Id == cuenta.Id).Where(q => q.Value < 0 ).Select(q => q.Value)).Sum();
            var hijos = _context.AccountingAcount.Where(q => q.FatherAccount.Id == cuenta.Id).OrderBy(q => q.Account).ToList();
            if (hijos.Count() == 0)
                return valores;   
            foreach (AccountingAccount hijo in hijos)
            {
                var v = obtenervalor(hijo,fechas);
                valores.debe += v.debe;
                valores.haber += v.haber;
            }
            return valores;
        }

        // GET api/<ReportsController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ReportsController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ReportsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ReportsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}

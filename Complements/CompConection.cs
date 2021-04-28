using FinancesApi.Data;
using FinancesApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Complements
{
    public class CompConection
    {
        private readonly Context _context;
        public Company company { get; set; }
        public List<Rucs> rucs { get; set; }
        public CompConection() { }

        public CompConection(Company c, List<Rucs> r)
        {
            company = c;
            if(r!= null)
            {
                rucs = r;
            }
        }
    }
}

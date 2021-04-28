using FinancesApi.Data;
using FinancesApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Complements
{
    public class ConConection
    {
        private readonly Context _context;
        public Country country { get; set; }
        public List<Region> region { get; set; }
        public List<City> city { get; set; }
        
        public ConConection()
        {

        }
        public ConConection(Country c , List<Region> r , List<City> ct)
        {
            country = c;
            if (r != null)
            {
                region = r;
                if (ct != null)
                {
                    city = ct;
                }
            }
        }
    }
}

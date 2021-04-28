using FinancesApi.Data;
using FinancesApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Complements
{
    public class RegConection
    {

        public Document Document { get; set; }

        public List<Registry> Registries { get; set; }

        public RegConection() 
        {
        }
        public RegConection(Document d, List<Registry> r)
        {
            Document = d;
            if (r != null)
                Document.Registries = r;
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Filter
    {
        public DateTime Dstart { get; set; }
        public DateTime Dend { get; set; }

        public Filter() 
        {
        }

        public Filter(DateTime d1, DateTime d2) 
        {
            Dstart = d1;
            Dend = d2;
        }
    }
}

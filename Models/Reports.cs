using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Reports
    {
        public int Id { get; set; }
        public String Account { get; set; }
        public String Name { get; set; }
        public int Level { get; set; }
        public int? Father { get; set; }
        public value Value { get; set; }

    }

    public class value 
    {
        public decimal debe { get; set; }
        public decimal haber { get; set; }

        public value() 
        {
            debe = 0;
            haber = 0;
        }
    }
}

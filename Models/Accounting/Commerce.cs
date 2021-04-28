using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Commerce
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DateFounded { get; set; }
        public virtual Company Company { get; set; }
        //public virtual ICollection<AccountingAccount> AccountingAcounts { get; set; }
    }
}

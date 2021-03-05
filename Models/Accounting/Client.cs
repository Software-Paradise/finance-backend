using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class Client
    {
        public string Id { get; set; }//this field represente the ruc
        public string  Name { get; set; }
        public int? FatherAccountId { get; set; }
        public virtual AccountingAccount FatherAccount { get; set; }
        public virtual ICollection<Registry> Registries { get; set; }
    }
}

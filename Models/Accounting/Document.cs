using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class Document
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public string Effect { get; set; }
        public int AccountingAccountId { get; set; }
        public virtual AccountingAccount AccountingAccount { get; set; }
        public virtual List<Registry> Registries { get; set; }

    }
}

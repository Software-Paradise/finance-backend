using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class Provider
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int? FatherAccountId { get; set; }
        public virtual AccountingAccount FatherAccount { get; set; } // padre
        public virtual ICollection<Registry> Registries { get; set; } //hijo
    }
}

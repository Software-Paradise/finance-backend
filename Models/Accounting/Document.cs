using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class Document
    {
        public string Id { get; set; }
        public DateTime date { get; set; }
        public string Description { get; set; }
        public virtual List<Registry> Registries { get; set; }

    }
}

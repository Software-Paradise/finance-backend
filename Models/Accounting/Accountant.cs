using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class Accountant
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Registry> Registries { get; set; }
    }
}

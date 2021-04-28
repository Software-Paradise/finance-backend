using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class AplicationUser: IdentityUser
    {
        public virtual ICollection<Rucs> Rucs { get; set; }
        public virtual ICollection<Registry> Registries { get; set; }
    }
}

using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Roles : IdentityRole
    {
        //public Roles(string roleName) : base(roleName)
        //{
        //}

        public virtual ICollection<Permissions> permissions { get; set; }
    }
}

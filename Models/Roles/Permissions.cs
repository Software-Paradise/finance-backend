using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Permissions
    {
        public int Id { get; set; }
        public string RolesId { get; set; }
        public int EndpointId { get; set; }
        public virtual Roles Roles { get; set; }
        public virtual Endpoint Endpoint { get; set; }
    }
}

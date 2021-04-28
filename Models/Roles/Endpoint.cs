using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Endpoint
    {
        public int Id { get; set; }
        public int ControllersId { get; set; }
        public int RequestId { get; set; }
        public string Action { get; set; }
        public virtual ICollection<Permissions> Permissions { get; set; }
        public virtual Controller Controllers { get; set; }
        public virtual Request Request { get; set; }
    }
}

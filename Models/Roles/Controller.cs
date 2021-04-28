using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Controller
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Endpoint> Endpoints { get; set; }
    }
}

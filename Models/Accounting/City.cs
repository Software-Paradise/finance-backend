using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class City
    {
        public string Id { get; set; }
        public string RegionId { get; set; }
        public string Name { get; set; }
        public virtual Region Region { get; set; }
        public virtual List<BranchOffice> BranchOffices { get; set;}
    }
}

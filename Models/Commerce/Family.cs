using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Family
    {
        public int Id { get; set; }
        public int SubGroupId { get; set; }
        public string Name { get; set; }
        public virtual SubGroup SubGroups { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}

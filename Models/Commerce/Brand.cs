using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Brand
    {
        public int Id { get; set; }
        public String Name { get; set; }
        public virtual ICollection<Item> Items { get; set; }
    }
}

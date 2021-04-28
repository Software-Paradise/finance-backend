using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public int FamilyId { get; set; }
        public string Name { get; set; }
        public virtual Family Family { get; set; }
        public virtual ICollection<Item> Items { get; set; }
    }
}

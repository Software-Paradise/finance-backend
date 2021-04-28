using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Item
    {
        public int Id { get; set; }
        public int BrandId { get; set; }
        public int ProductId { get; set; }
        public float Price { get; set; }
        public virtual Brand Brand { get; set; }
        public virtual Product Product { get; set; }
        public virtual ICollection<Kardex> Kardices { get; set; }
    }
}

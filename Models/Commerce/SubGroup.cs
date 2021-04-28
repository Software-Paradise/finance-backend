using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class SubGroup
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public string Name { get; set; }
        public virtual Group Groups { get; set; }
        public virtual ICollection<Family> Families { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class Company
    {
        [Key]
        public string Id { get; set; }
        [MaxLength(150)]
        public string Name { get; set; }
        public virtual ICollection<Commerce> Commerces { get; set; }
        public virtual ICollection<Rucs> Rucs { get; set; }
    }
}

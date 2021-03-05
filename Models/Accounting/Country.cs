using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class Country
    {
        [Key]
        public string Id { get; set; }
        [MaxLength(150)]
        public string Name { get; set; }
        public virtual ICollection<Region> Regions { get; set; }
    }
}

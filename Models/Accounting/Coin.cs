using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class Coin
    {
        public string Id { get; set; }
        public string Name { get; set; }

        public virtual ICollection<Registry> Registries { get; set; }
    }
}

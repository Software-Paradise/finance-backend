using FinancesApi.Models.Accounting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class BranchOffice
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public string Direction { get; set; }
        //public string RucsId { get; set; }
        public string CityId { get; set; }
        //public virtual Rucs Rucs { get; set; } 
        public virtual City City { get; set; }
        public ICollection<Registry> Registries { get; set; }
        
        //branchofficeXCoin
        public ICollection<BranchOfficeXCoin> BranchOfficeXCoins { get; set; }
    }
}

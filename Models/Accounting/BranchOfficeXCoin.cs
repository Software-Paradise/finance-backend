using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models.Accounting
{
    public class BranchOfficeXCoin
    {
        public int Id { get; set; }
        public virtual BranchOffice BranchOffice { get; set; }
        public virtual Coin Coin { get; set; }
    }
}

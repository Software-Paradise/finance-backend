using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class Rucs
    {
        public string Id { get; set; }
        public string CompanyId   { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<AccountingAccount> AccountingAccounts { get; set; }
        //public virtual ICollection<BranchOffice> BranchOffices { get; set; }
    }
}

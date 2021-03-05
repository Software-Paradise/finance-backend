using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class CounterPart
    {
        public string Id { get; set; }
        public int AccountDebitId { get; set; }
        public int AccountCreditId { get; set; }
        public virtual AccountingAccount AccountDebit { get; set; }
        public virtual AccountingAccount AccountCredit { get; set; }
    }
}

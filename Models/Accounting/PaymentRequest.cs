using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models.Accounting
{
    public class PaymentRequest
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int? FatherAccountId { get; set; }
        public virtual AccountingAccount FatherAccount { get; set; }
        public virtual ICollection<Registry> Registries { get; set; }
    }
}

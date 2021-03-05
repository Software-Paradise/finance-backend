using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Org.BouncyCastle.Asn1.Crmf;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class AccountingAccount
    {
        public int Id { get; set; }
        public string Account { get; set; }
        public string Heading { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public string Notes { get; set; }
        public int? FatherAccountId { get; set; }
        public virtual AccountingAccount FatherAccount { get; set; }
        public virtual Commerce Commerce { get; set; }
        public virtual ICollection<AccountingAccount> Childrens { get; set; }
        public virtual ICollection<Registry> Registries { get; set; }
        public virtual ICollection<Document> Documents { get; set; }
        public virtual ICollection<CounterPart> Debits { get; set; }
        public virtual ICollection<CounterPart> Credits { get; set; }
        public virtual ICollection<Provider> Providers { get; set; }
        public virtual ICollection<Client> Clients { get; set; }

    }
}

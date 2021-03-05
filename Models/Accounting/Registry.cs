using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class Registry
    {
        public int Id { get; set; }
        public string Reference { get; set; } /* codigo de comprobante*/
        public int Condition { get; set; } /*1-revisado, 2-autorizado, 3-entregado*/
        public decimal Value { get; set; } /* si es positivo es debe y si es negativo es haber */
        public decimal ExchangeRate { get; set; }/* tasa de cambio */
        public decimal DolarValue { get; set; }/* valor dolár */
        public int Consecutive { get; set; } /* consecutivo*/
        public string DocumentId { get; set; } /* cuenta contable */
        public int? BranchOfficeId { get; set; }/* sucursal de aqui se sabra, desde la ciudad hasta la empresa a la cual se le realiza el comprobante contable */
        public int? CoinId { get; set; }
        public string ClientId { get; set; }
        public string ProviderId { get; set; }
        public string AccountantId { get; set; }
        public int AccountId { get; set; }
        public virtual AccountingAccount Account { get; set; }
        public virtual Document Document { get; set; }
        public virtual BranchOffice BranchOffice { get; set; }
        public virtual Coin Coin { get; set; }
        public virtual Client Client { get; set; }
        public virtual Provider Provider { get; set; }
        public virtual Accountant Accountant { get; set; }
    }
}

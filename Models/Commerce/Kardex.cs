using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class Kardex
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public DateTime Date { get; set; }
        public float Quantity { get; set; }
        public float Pirce { get; set; } //precio
        public float Value { get; set; } //costo
        public string Create { get; set; }
        public string Modify { get; set; }
    }
}

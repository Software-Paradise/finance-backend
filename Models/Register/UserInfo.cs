using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public partial class UserInfo
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Rol { get; set; }
    }
}

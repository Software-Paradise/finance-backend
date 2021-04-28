using FinancesApi.Data;
using FinancesApi.Models;
using Microsoft.AspNetCore.Identity;
using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Complements
{
    public class Conection
    {
        private readonly Context _context;
        public Conection (Context context)
        {
            _context = context;
        }
        //private readonly Context _context;
        //private readonly UserManager<AplicationUser> _userManager;

        //public Conection
        //(
        //    Context context,
        //    UserManager<AplicationUser> userManager
        //)
        //{
        //    _userManager = userManager;
        //    _context = context;
        //}

        public Boolean Verification(string rol, string request)
        {
            var idrol = _context.Roles
                .Where(x => x.Name == rol)
                .Select(x => x.Id)
                .ToString();
            var idendpoint = _context.Endpoints
                .Where(x => x.Action == request) //cambiar action por el tipo de valor correspondiente
                .Select(x => x.Id)
                .ToString();
            int id = int.Parse(idendpoint); //cambiar esto
            var permiso = _context.Permissions
                .Where(x => x.RolesId == idrol && x.EndpointId == id) //cambiar esto
                .Select(x => x.Id);
            if (permiso != null)
            {
                return true;
            }
            return false;
        }
    }
}

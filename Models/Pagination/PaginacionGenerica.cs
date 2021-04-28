using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Models
{
    public class PaginacionGenerica<T> where T : class
    { 
        //pagina que se mostrara
        public int PaginaActual { get; set; }
        //numero total de registros en la pagina
        public int RegistrosPorPagina { get; set; }
        //numero de registros total
        public int TotalRegistros { get; set; }
        //numero total de paginas
        public int TotalPaginas { get; set; }
        //busqueda en los registros
        public string BusquedaActual { get; set; }
        //columna por la que se ordenara
        public string OrdenActual { get; set; }
        //tipo de ordenacion que tendra ascendente o descendente
        public string TipoOrdenActual { get; set; }
        //resultado devuelto por la consulta
        public IEnumerable<T> Resultado { get; set; }
    }
}

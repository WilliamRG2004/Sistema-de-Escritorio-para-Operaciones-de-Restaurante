using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NTipoReserva
    {
        private DTipoReserva dTipoReserva = new DTipoReserva();

        public String Registrar(TipoReserva tipoReserva)
        {
            return dTipoReserva.Registrar(tipoReserva);
        }

        public String Modificar(TipoReserva tipoReserva)
        {
            return dTipoReserva.Modificar(tipoReserva);
        }

        public String Eliminar(int id_TipoReserva)
        {
            return dTipoReserva.Eliminar(id_TipoReserva);
        }

        public List<TipoReserva> ListarTodo()
        {
            return dTipoReserva.ListarTodo();
        }

    }
}

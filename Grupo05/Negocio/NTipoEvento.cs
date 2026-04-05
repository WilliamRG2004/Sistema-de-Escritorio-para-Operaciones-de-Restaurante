using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NTipoEvento
    {
        private DTipoEvento dTipoEvento = new DTipoEvento();

        public String Registrar(TipoEvento tipoEvento)
        {
            return dTipoEvento.Registrar(tipoEvento);
        }

        public String Modificar(TipoEvento tipoEvento)
        {
            return dTipoEvento.Modificar(tipoEvento);
        }

        public String Eliminar(int id_TipoEvento)
        {
            return dTipoEvento.Eliminar(id_TipoEvento);
        }

        public List<TipoEvento> ListarTodo()
        {
            return dTipoEvento.ListarTodo();

        }
        public List<TipoEvento> ListarPorNombre(string nombreProducto)
        {
            return dTipoEvento.ListarPorNombre(nombreProducto);
        }

    }
}

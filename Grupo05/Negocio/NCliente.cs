using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NCliente
    {
        private DCliente dCliente = new DCliente();

        public String Registrar(Cliente cliente)
        {
            return dCliente.Registrar(cliente);
        }

        public String Modificar(Cliente cliente)
        {
            return dCliente.Modificar(cliente);
        }

        public String Eliminar(int id_Cliente)
        {
            return dCliente.Eliminar(id_Cliente);
        }

        public List<Cliente> ListarTodo()
        {
            return dCliente.ListarTodo();
        }
    }
}

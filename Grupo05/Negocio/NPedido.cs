using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NPedido
    {
        private DPedido dPedido = new DPedido();

        public String Registrar(Pedido pedido)
        {
           

            
            return dPedido.Registrar(pedido);
        }

        public String Modificar(Pedido pedido)
        {
            return dPedido.Modificar(pedido);
        }

        public String Eliminar(int id_Pedido)
        {
            return dPedido.Eliminar(id_Pedido);
        }

        public List<Pedido> ListarTodo()
        {
            return dPedido.ListarTodo();
        }

        public String Desasignar(int pedido_id, int id_producto)
        {
            return dPedido.Desasignar(pedido_id, id_producto);
        }


        public List<Pedido> BuscarPorNombreDeUsuario(String nombre)
        {
            return dPedido.BuscarPorNombreDeUsuario(nombre);
        }
        public List<Pedido> OrdenarPrecio()
        {
            return dPedido.OrdenarPrecio();
        }
    }
}

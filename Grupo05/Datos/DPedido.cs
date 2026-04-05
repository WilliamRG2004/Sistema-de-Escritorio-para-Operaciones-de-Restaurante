using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DPedido
    {
        public String Registrar(Pedido pedido)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.Pedido.Add(pedido);
                    context.SaveChanges();
                }
                return "Registrado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(Pedido pedido)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Pedido pedidoTemp = context.Pedido.Find(pedido.IdPedido);
                    context.SaveChanges();
                }
                return "Modificado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int id_Pedido)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Pedido pedidoTemp = context.Pedido.Find(id_Pedido);
                    context.Pedido.Remove(pedidoTemp);
                    context.SaveChanges();
                }
                return "Eliminado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Pedido> ListarTodo()
        {
            List<Pedido> pedidos = new List<Pedido>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    // Solución error en DatagriView
                    context.Configuration.LazyLoadingEnabled = false;
                    pedidos = context.Pedido.ToList();

                    




                }
                return pedidos;
            }
            catch (Exception ex)
            {
                return pedidos;
            }

        }


        public String Desasignar(int pedido_id, int id_producto)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    ReservaMesa reservaMesaTemp = context.ReservaMesa.Find(pedido_id, id_producto);
                    context.ReservaMesa.Remove(reservaMesaTemp);
                    context.SaveChanges();
                }
                return "Desasignado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        public List<Pedido> BuscarPorNombreDeUsuario(String nombre)
        {
            List<Pedido> pedidos = new List<Pedido>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    // Solución error en DatagriView
                    context.Configuration.LazyLoadingEnabled = false;
                    pedidos = context.Pedido.Where(v => v.Usuario.NombreUsuario.Contains(nombre)).ToList();
                }
                return pedidos;
            }
            catch (Exception ex)
            {
                return pedidos;
            }
        }
        public List<Pedido> OrdenarPrecio()
        {
            List<Pedido> pedidos = new List<Pedido>();
            try
            {
                using (var context = new DBEFEntities())
                {

                    pedidos = context.Pedido.OrderBy(a => a.Total).ToList();


                }
                return pedidos;



            }
            catch (Exception ex)
            {
                return pedidos;
            }
        }

    }
}

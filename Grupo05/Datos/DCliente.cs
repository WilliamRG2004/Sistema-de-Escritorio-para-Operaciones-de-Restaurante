using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DCliente
    {
        public String Registrar(Cliente cliente)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.Cliente.Add(cliente);
                    context.SaveChanges();
                }
                return "Registrado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(Cliente cliente)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Cliente clienteTemp = context.Cliente.Find(cliente.IdCliente);
                    clienteTemp.NombreCliente = cliente.NombreCliente;
                    clienteTemp.Apellido_Paterno = cliente.Apellido_Paterno;
                    clienteTemp.Apellido_Materno = cliente.Apellido_Materno;
                    clienteTemp.Telefono_Cliente = cliente.Telefono_Cliente;
                    context.SaveChanges();
                }
                return "Modificado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int id_Cliente)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Cliente clienteTemp = context.Cliente.Find(id_Cliente);
                    context.Cliente.Remove(clienteTemp);
                    context.SaveChanges();
                }
                return "Eliminado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Cliente> ListarTodo()
        {
            List<Cliente> clientees = new List<Cliente>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    // Solución error en DatagriView
                    context.Configuration.LazyLoadingEnabled = false;
                    clientees = context.Cliente.ToList();
                }
                return clientees;
            }
            catch (Exception ex)
            {
                return clientees;
            }
        }
    }
}

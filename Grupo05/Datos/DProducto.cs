using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DProducto
    {
        public String Registrar(Producto producto)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.Producto.Add(producto);
                    context.SaveChanges();
                }
                return "Registrado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(Producto producto)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Producto productoTemp = context.Producto.Find(producto.IdProducto);
                    productoTemp.NombreProducto = producto.NombreProducto;
                    productoTemp.Precio = producto.Precio;
                    context.SaveChanges();
                }
                return "Modificado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int id_Producto)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Producto productoTemp = context.Producto.Find(id_Producto);
                    context.Producto.Remove(productoTemp);
                    context.SaveChanges();
                }
                return "Eliminado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Producto> ListarTodo(int id_Categoria)
        {
            List<Producto> productos = new List<Producto>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    // Solución error en DatagriView
                    context.Configuration.LazyLoadingEnabled = false;
                    productos = context.Producto.Where(v => v.IdCategoria == id_Categoria).ToList();
                }
                return productos;
            }
            catch (Exception ex)
            {
                return productos;
            }
        }

        




    }
}

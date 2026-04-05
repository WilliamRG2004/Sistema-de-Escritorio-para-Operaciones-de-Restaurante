using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DCategoria
    {
        public String Registrar(Categoria categoria)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.Categoria.Add(categoria);
                    context.SaveChanges();
                }
                return "Registrado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(Categoria categoria)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Categoria categoriaTemp = context.Categoria.Find(categoria.IdCategoria);
                    categoriaTemp.NombreCategoria = categoria.NombreCategoria;
                    context.SaveChanges();
                }
                return "Modificado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int id_Categoria)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Categoria categoriaTemp = context.Categoria.Find(id_Categoria);
                    context.Categoria.Remove(categoriaTemp);
                    context.SaveChanges();
                }
                return "Eliminado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Categoria> ListarTodo()
        {
            List<Categoria> categoriaes = new List<Categoria>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    // Solución error en DatagriView
                    context.Configuration.LazyLoadingEnabled = false;
                    categoriaes = context.Categoria.ToList();
                }
                return categoriaes;
            }
            catch (Exception ex)
            {
                return categoriaes;
            }
        }
    }
}

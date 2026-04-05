using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DTipoEvento
    {
        public String Registrar(TipoEvento tipoEvento)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.TipoEvento.Add(tipoEvento);
                    context.SaveChanges();
                }
                return "Registrado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(TipoEvento tipoEvento)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    TipoEvento tipoEventoTemp = context.TipoEvento.Find(tipoEvento.IdTipoEvento);
                    tipoEventoTemp.NombreTipoEvento = tipoEvento.NombreTipoEvento;
                    context.SaveChanges();
                }
                return "Modificado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int id_TipoEvento)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    TipoEvento tipoEventoTemp = context.TipoEvento.Find(id_TipoEvento);
                    context.TipoEvento.Remove(tipoEventoTemp);
                    context.SaveChanges();
                }
                return "Eliminado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<TipoEvento> ListarTodo()
        {
            List<TipoEvento> tipoEventoes = new List<TipoEvento>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    // Solución error en DatagriView
                    context.Configuration.LazyLoadingEnabled = false;
                    tipoEventoes = context.TipoEvento.ToList();
                }
                return tipoEventoes;
            }
            catch (Exception ex)
            {
                return tipoEventoes;
            }
        }
        public List<TipoEvento> ListarPorNombre(string nombreProducto)
        {
            using (var context = new DBEFEntities())
            {
                return context.TipoEvento.Where(p => p.NombreTipoEvento == nombreProducto).ToList();
            }
        }


    }
}

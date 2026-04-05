using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DTipoReserva
    {
        public String Registrar(TipoReserva tipoReserva)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.TipoReserva.Add(tipoReserva);
                    context.SaveChanges();
                }
                return "Registrado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(TipoReserva tipoReserva)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    TipoReserva tipoReservaTemp = context.TipoReserva.Find(tipoReserva.IdTipoReserva);
                    tipoReservaTemp.NombreTipoReserva = tipoReserva.NombreTipoReserva;
                    context.SaveChanges();
                }
                return "Modificado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int id_TipoReserva)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    TipoReserva tipoReservaTemp = context.TipoReserva.Find(id_TipoReserva);
                    context.TipoReserva.Remove(tipoReservaTemp);
                    context.SaveChanges();
                }
                return "Eliminado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<TipoReserva> ListarTodo()
        {
            List<TipoReserva> tipoReservaes = new List<TipoReserva>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    // Solución error en DatagriView
                    context.Configuration.LazyLoadingEnabled = false;
                    tipoReservaes = context.TipoReserva.ToList();
                }
                return tipoReservaes;
            }
            catch (Exception ex)
            {
                return tipoReservaes;
            }
        }
    }
}

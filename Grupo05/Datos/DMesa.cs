using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DMesa
    {
        public String Registrar(Mesa mesa)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.Mesa.Add(mesa);
                    context.SaveChanges();
                }
                return "Registrado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(Mesa mesa)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Mesa mesaTemp = context.Mesa.Find(mesa.IdMesa);
                    mesaTemp.NombreMesa = mesa.NombreMesa;
                    mesaTemp.NumeroSillas = mesa.NumeroSillas;
                    context.SaveChanges();
                }
                return "Modificado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int id_mesa)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Mesa mesaTemp = context.Mesa.Find(id_mesa);
                    context.Mesa.Remove(mesaTemp);
                    context.SaveChanges();
                }
                return "Eliminado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Mesa> ListarTodo()
        {
            List<Mesa> mesas = new List<Mesa>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.Configuration.LazyLoadingEnabled = false;
                    mesas = context.Mesa.ToList();
                }
                return mesas;
            }
            catch (Exception ex)
            {
                return mesas;
            }
        }
    }
}

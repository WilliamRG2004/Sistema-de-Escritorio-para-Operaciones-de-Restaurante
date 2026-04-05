using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DReservaMesa
    {
        public String Asignar(ReservaMesa reservaMesa)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.ReservaMesa.Add(reservaMesa);
                    context.SaveChanges();
                }
                return "Asignado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Desasignar(int mesa_id, int id_reserva)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    ReservaMesa reservaMesaTemp = context.ReservaMesa.Find(mesa_id, id_reserva);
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

        public List<ReservaMesa> ListarTodo()
        {
            List<ReservaMesa> reservaMesas = new List<ReservaMesa>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.Configuration.LazyLoadingEnabled = false;
                    reservaMesas = context.ReservaMesa.ToList();
                }
                return reservaMesas;
            }
            catch (Exception ex)
            {
                return reservaMesas;
            }
        }


    }
}

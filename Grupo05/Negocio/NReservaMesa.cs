using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NReservaMesa
    {


        private DReservaMesa dReservaMesa = new DReservaMesa();

        public String Asignar(ReservaMesa reservaMesa)
        {
            return dReservaMesa.Asignar(reservaMesa);
        }

        public String Desasignar(int docente_id, int id_curso)
        {
            return dReservaMesa.Desasignar(docente_id, id_curso);
        }

        public List<ReservaMesa> ListarTodo()
        {
            return dReservaMesa.ListarTodo();
        }
    }
}

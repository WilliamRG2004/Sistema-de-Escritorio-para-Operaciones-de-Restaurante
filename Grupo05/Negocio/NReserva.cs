using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NReserva
    {
        private DReserva dReserva = new DReserva();

        public String Registrar(Reserva reserva)
        {
            return dReserva.Registrar(reserva);
        }

        public String Modificar(Reserva reserva)
        {
            return dReserva.Modificar(reserva);
        }

        public String Eliminar(int id_Reserva)
        {
            return dReserva.Eliminar(id_Reserva);
        }

        public List<Reserva> ListarTodo()
        {
            return dReserva.ListarTodo();
        }

        public List<Reserva> BuscarPorNombreDeCliente(String nombre)
        {
            return dReserva.BuscarPorNombreDeCliente(nombre);
        }

       


    }
}

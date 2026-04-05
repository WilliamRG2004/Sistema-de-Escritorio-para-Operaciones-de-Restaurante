using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DReserva
    {
        public String Registrar(Reserva reserva)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.Reserva.Add(reserva);
                    context.SaveChanges();
                }
                return "Registrado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(Reserva reserva)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Reserva reservaTemp = context.Reserva.Find(reserva.IdReserva);
                    reservaTemp.Observacion = reserva.Observacion;
                    context.SaveChanges();
                }
                return "Modificado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int id_Reserva)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Reserva reservaTemp = context.Reserva.Find(id_Reserva);
                    context.Reserva.Remove(reservaTemp);
                    context.SaveChanges();
                }
                return "Eliminado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Reserva> ListarTodo()
        {
            List<Reserva> reservas = new List<Reserva>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    // Solución error en DatagriView
                    context.Configuration.LazyLoadingEnabled = false;
                    reservas = context.Reserva.ToList();

                    //var infoQuery =
                    //    from emp1 in context.Cliente
                    //    from emp2 in emp1.Reserva
                    //    where emp1.IdCliente == emp2.IdCliente
                    //    select emp1.IdCliente;

                    //    List < Reserva > query = from p in infoQuery.AsEnumerable()
                    //                             select new Reserva
                    //                             {
                    //                                 IdReserva = (int?)p["IdReserva"],
                    //                                 IdCliente = p["IdCliente"],
                    //                                 Cliente = p["Cliente"],
                    //                                 Cliente = p["Cliente"],

                    //                             };


                    //var result = from Reserva in context.Reserva
                    //             join Cliente in context.Cliente on Reserva.IdCliente equals Cliente.IdCliente
                    //             select new Reserva()
                    //             {
                    //                 IdReserva = Reserva.IdCliente,
                    //                 IdCliente = Cliente.IdCliente,
                    //             };



                    //var result = from Reserva in context.Reserva
                    //             join Cliente in context.Cliente on Reserva.IdCliente equals Cliente.IdCliente select Cliente.IdCliente;
                    //  List<Reserva> querys = from p in result.AsEnumerable()
                    //      select new Reserva
                    //      {
                    //        IdReserva = int.Parse("")


                    //      };






                }
                return reservas;
            }
            catch (Exception ex)
            {
                return reservas;
            }







        }

        public List<Reserva> BuscarPorNombreDeCliente(String nombre)
        {
            List<Reserva> reservas = new List<Reserva>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    // Solución error en DatagriView
                    context.Configuration.LazyLoadingEnabled = false;
                    reservas = context.Reserva.Where(v => v.Cliente.NombreCliente.Contains(nombre)).ToList();
                }
                return reservas;
            }
            catch (Exception ex)
            {
                return reservas;
            }
        }

        

       





    }
}

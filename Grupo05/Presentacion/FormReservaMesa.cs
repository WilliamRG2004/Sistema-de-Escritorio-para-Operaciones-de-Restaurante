using Datos;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FormReservaMesa : Form
    {
        private NReservaMesa nReservaMesa = new NReservaMesa();
        private NReserva nReserva = new NReserva();
        private NMesa nMesa = new NMesa();
        public FormReservaMesa()
        {
            InitializeComponent();
            MostrarMesas(nMesa.ListarTodo());
            MostrarReserva(nReserva.ListarTodo());
            MostrarReservaMesa(nReservaMesa.ListarTodo());
        }

        private void MostrarMesas(List<Mesa> docentes)
        {
            cbMesa.DataSource = null;
            if (docentes.Count == 0)
            {
                return;
            }
            else
            {
                cbMesa.DataSource = docentes;
                cbMesa.ValueMember = "IdMesa";
                cbMesa.DisplayMember = "NombreMesa";
            }
        }

        private void MostrarReserva(List<Reserva> reservas)
        {
            cbReserva.DataSource = null;
            if (reservas.Count == 0)
            {
                return;
            }
            else
            {
                cbReserva.DataSource = reservas;
                cbReserva.ValueMember = "IdReserva";
                cbReserva.DisplayMember = "NombreReserva";
            }
        }

        private void MostrarReservaMesa(List<ReservaMesa> docentexReserva)
        {
            dgReservaMesas.DataSource = null;
            if (docentexReserva.Count == 0)
            {
                return;
            }
            else
            {
                dgReservaMesas.DataSource = docentexReserva;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDesasignar_Click(object sender, EventArgs e)
        {
            if (dgReservaMesas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una asignación");
                return;
            }
            int reserva_id = int.Parse(cbReserva.SelectedValue.ToString());
            int id_mesa = int.Parse(cbMesa.SelectedValue.ToString());


            String mensaje = nReservaMesa.Desasignar(reserva_id,id_mesa);
            MessageBox.Show(mensaje);

            MostrarReservaMesa(nReservaMesa.ListarTodo());
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            
            if (cbMesa.Text == "" || cbReserva.Text == "" )
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            int reserva_id = int.Parse(cbReserva.SelectedValue.ToString());
            int id_mesa = int.Parse(cbMesa.SelectedValue.ToString());

            ReservaMesa reservaMesa = new ReservaMesa()
            {
                IdReserva = reserva_id,
                IdMesa = id_mesa,
            };

            String mensaje = nReservaMesa.Asignar(reservaMesa);
            MessageBox.Show(mensaje);

            MostrarReservaMesa(nReservaMesa.ListarTodo());


        }




    }
}

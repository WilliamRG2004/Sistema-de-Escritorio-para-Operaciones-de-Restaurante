using Datos;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FormReserva : Form
    {
        private NCliente nCliente = new NCliente();
        private int idCliente = 0;
        private NTipoReserva nTipoReserva = new NTipoReserva();
        private int idTipoReserva = 0;
        private NTipoEvento nTipoEvento = new NTipoEvento();
        private int idTipoEvento = 0;
        private bool blnReserva = false;
        private NReserva nReserva = new NReserva();



        private NUsuario nUsuario = new NUsuario();
        


        public FormReserva()
        {
            InitializeComponent();

            MostrarReserva(nReserva.ListarTodo());


             MostrarCliente(nCliente.ListarTodo());

            idCliente = Convert.ToInt32(cbCliente.SelectedValue.ToString());

            MostarTipoReserva(nTipoReserva.ListarTodo());

            idTipoReserva = Convert.ToInt32(cbTipoReserva.SelectedValue.ToString());


            MostrarTipoEvento(nTipoEvento.ListarTodo());

            idTipoEvento = Convert.ToInt32(cbTipoReserva.SelectedValue.ToString());

            blnReserva = true;

        }
        private void MostrarCliente(List<Cliente> clientes)
        {
            cbCliente.DataSource = null;
            if (clientes.Count == 0)
            {
                return;
            }
            else
            {
                cbCliente.DataSource = clientes;
                cbCliente.DisplayMember = "Dni";
                cbCliente.ValueMember = "IdCliente";


            }
        }
        private void MostarTipoReserva(List<TipoReserva> tipoReservas)
        {
            cbTipoReserva.DataSource = null;
            if (tipoReservas.Count == 0)
            {
                return;
            }
            else
            {
                cbTipoReserva.DataSource = tipoReservas;
                cbTipoReserva.DisplayMember = "NombreTipoReserva";
                cbTipoReserva.ValueMember = "IdTipoReserva";

            }
        }
        private void MostrarTipoEvento(List<TipoEvento> tipoEventos)
        {
            cbTipoEvento.DataSource = null;
            if (tipoEventos.Count == 0)
            {
                return;
            }
            else
            {
                cbTipoEvento.DataSource = tipoEventos;

                cbTipoEvento.DisplayMember = "NombreTipoEvento";
                cbTipoEvento.ValueMember = "IdTipoEvento";

            }
        }

        private void MostrarReserva(List<Reserva> reservas)
        {
            dgReserva.DataSource = null;
            if (reservas.Count == 0)
            {
                return;
            }
            else
            {
                dgReserva.DataSource = reservas;


            }
        }



        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if ( dtpFecha.Text == ""||tbNombreReserva.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            int idcliente = int.Parse(cbCliente.SelectedValue.ToString());
            int idTipoReserva = int.Parse(cbTipoReserva.SelectedValue.ToString());
            int idTipoEvento = int.Parse(cbTipoEvento.SelectedValue.ToString());
            
            Reserva reserva = new Reserva()
            {
                 IdCliente= idcliente,
                IdTipoReserva = idTipoReserva,
                IdTipoEvento = idTipoEvento,
                Observacion=tbObservacion.Text,
                FechaCreacion=dtpFecha.Value.Date,
                IdUsuario =Program.Globales.gintIdUsauario,
                NombreReserva=tbNombreReserva.Text,
                
                
            };

            String mensaje = nReserva.Registrar(reserva);
            MessageBox.Show(mensaje);

            MostrarReserva(nReserva.ListarTodo());


            //var query = from Reserva in reserva
            //             join Cliente in db.Ventas on usuario.Id equals venta.UsuarioId into gj
            //             select new Usuario()
            //             {
            //                 ID = usuario.Id,
            //                 Nombre = usuario.Nombre,
            //                 Ventas = gj
            //             };

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgReserva.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un curso");
                return;
            }

            if (dtpFecha.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }
            int id_reserva= int.Parse(dgReserva.SelectedRows[0].Cells[0].Value.ToString());
            int idcliente = int.Parse(cbCliente.SelectedValue.ToString());
            int idTipoReserva = int.Parse(cbTipoReserva.SelectedValue.ToString());
            int idTipoEvento = int.Parse(cbTipoEvento.SelectedValue.ToString());

            Reserva reserva = new Reserva()
            {
                IdReserva = id_reserva,
                IdCliente = idcliente,
                IdTipoReserva = idTipoReserva,
                IdTipoEvento = idTipoEvento,
                Observacion = tbObservacion.Text,
                NombreReserva=tbNombreReserva.Text,
            };

            String mensaje = nReserva.Modificar(reserva);
            MessageBox.Show(mensaje);

            MostrarReserva(nReserva.ListarTodo());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgReserva.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un curso");
                return;
            }

            int id_reserva = int.Parse(dgReserva.SelectedRows[0].Cells[0].Value.ToString());
            String mensaje = nReserva.Eliminar(id_reserva);
            MessageBox.Show(mensaje);

            MostrarReserva(nReserva.ListarTodo());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        
        
        
        private void cbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (blnReserva == false)
            {

                return;
            }
            else
            {
                idCliente = int.Parse(cbCliente.SelectedValue.ToString());

            }
        }

        private void cbTipoReserva_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (blnReserva == false)
            {

                return;
            }
            else
            {
                idTipoReserva = int.Parse(cbTipoReserva.SelectedValue.ToString());

            }
        }

        private void cbTipoEvento_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (blnReserva == false)
            {

                return;
            }
            else
            {
                idTipoEvento = int.Parse(cbTipoEvento.SelectedValue.ToString());
            }
        }

        private void btnReservaMesa_Click(object sender, EventArgs e)
        {

            FormReservaMesa form=new FormReservaMesa();
            form.Show();
        }

        
    }
}

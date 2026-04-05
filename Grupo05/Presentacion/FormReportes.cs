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
    public partial class FormReportes : Form
    {
        private NPedido nPedido = new NPedido();
        private NUsuario nUsuario = new NUsuario();
        private NReserva nReserva = new NReserva();
        private NTipoEvento nTipoEvento = new NTipoEvento();
        public FormReportes()
        {
            InitializeComponent();
        }

        private void MostrarPedidos(List<Pedido> pedidos)
        {
            dgPedido.DataSource = null;
            if (pedidos.Count == 0)
            {
                return;
            }
            else
            {
                dgPedido.DataSource = pedidos;
            }
        }

        private void MostrarReservas(List<Reserva> reservas)
        {
            dtgBuscar.DataSource = null;
            if (reservas.Count == 0)
            {
                return;
            }
            else
            {
                dtgBuscar.DataSource = reservas;
            }
        }

        

        private void MostrarTipoEvento(List<TipoEvento> tipoEventos)
        {
            dtgBuscar.DataSource = null;
            if (tipoEventos.Count == 0)
            {
                return;
            }
            else
            {
                dtgBuscar.DataSource = tipoEventos;
            }
        }

        private void btnBuscarpedidoUsuario_Click(object sender, EventArgs e)
        {
            if (tbBuscarpedidoUsuario.Text == "")
            {
                MessageBox.Show("Ingrese nombre de usuario");
                return;
            }

            String nombre = tbBuscarpedidoUsuario.Text;
            MostrarPedidos(nPedido.BuscarPorNombreDeUsuario(nombre));
        }

        private void btnReservaxnombrecliente_Click(object sender, EventArgs e)
        {
            if (tbReservaxnombrecliente.Text == "")
            {
                MessageBox.Show("Ingrese nombre del cliente");
                return;
            }

            String nombre = tbReservaxnombrecliente.Text;
            MostrarReservas(nReserva.BuscarPorNombreDeCliente(nombre));
        }

        

        private void btnNombreCliente_Click(object sender, EventArgs e)
        {
            if (tbBuscarCliente.Text == "")
            {
                MessageBox.Show("Ingrese nombre");
                return;
            }

            String nombre = tbBuscarCliente.Text;
            MostrarReservas(nReserva.BuscarPorNombreDeCliente(nombre));

        }

        private void btnTipoEve_Click(object sender, EventArgs e)
        {
            if (tbTipoEvento.Text == "")
            {
                MessageBox.Show("Ingrese un nombre del tipo de evento");
                return;
            }
            string nombre = tbTipoEvento.Text;
            MostrarTipoEvento(nTipoEvento.ListarPorNombre(nombre));
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            MostrarPedidos(nPedido.OrdenarPrecio());
        }
    }
}

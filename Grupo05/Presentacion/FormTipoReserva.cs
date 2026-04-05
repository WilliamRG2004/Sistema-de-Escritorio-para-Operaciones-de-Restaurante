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
    public partial class FormTipoReserva : Form
    {
        private NTipoReserva nTipoReserva = new NTipoReserva();

        public FormTipoReserva()
        {
            InitializeComponent();
            MostrarTipoReservaes(nTipoReserva.ListarTodo());

        }
        private void MostrarTipoReservaes(List<TipoReserva> tipoReservaes)
        {
            dgTipoReservas.DataSource = null;
            if (tipoReservaes.Count == 0)
            {
                return;
            }
            else
            {
                dgTipoReservas.DataSource = tipoReservaes;
            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            TipoReserva tipoReserva = new TipoReserva()
            {
                NombreTipoReserva = tbNombre.Text
            };

            String mensaje = nTipoReserva.Registrar(tipoReserva);
            MessageBox.Show(mensaje);

            MostrarTipoReservaes(nTipoReserva.ListarTodo());


        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            if (dgTipoReservas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registro a modificar");
                return;
            }

            int id_tipoReserva = int.Parse(dgTipoReservas.SelectedRows[0].Cells[0].Value.ToString());

            TipoReserva tipoReserva = new TipoReserva()
            {
                IdTipoReserva = id_tipoReserva,
                NombreTipoReserva = tbNombre.Text
            };

            String mensaje = nTipoReserva.Modificar(tipoReserva);
            MessageBox.Show(mensaje);

            MostrarTipoReservaes(nTipoReserva.ListarTodo());


        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgTipoReservas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registro a eliminar");
                return;
            }

            int id_tipoReserva = int.Parse(dgTipoReservas.SelectedRows[0].Cells[0].Value.ToString());

            String mensaje = nTipoReserva.Eliminar(id_tipoReserva);
            MessageBox.Show(mensaje);

            MostrarTipoReservaes(nTipoReserva.ListarTodo());

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using Datos;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FormTipoEventos : Form
    {

        private NTipoEvento nTipoEvento = new NTipoEvento();

        public FormTipoEventos()
        {
            InitializeComponent();
            MostrarTipoEventoes(nTipoEvento.ListarTodo());





        }

        private void MostrarTipoEventoes(List<TipoEvento> tipoEventoes)
        {
            dgTipoEventos.DataSource = null;
            if (tipoEventoes.Count == 0)
            {
                return;
            }
            else
            {
                dgTipoEventos.DataSource = tipoEventoes;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "" || tbCodigo.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            TipoEvento tipoEvento = new TipoEvento()
            {
                NombreTipoEvento = tbNombre.Text,
                CodigoTipoEvento = tbCodigo.Text,
            };

            String mensaje = nTipoEvento.Registrar(tipoEvento);
            MessageBox.Show(mensaje);

            MostrarTipoEventoes(nTipoEvento.ListarTodo());
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == ""||tbCodigo.Text=="")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            if (dgTipoEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registro a modificar");
                return;
            }

            int id_tipoEvento = int.Parse(dgTipoEventos.SelectedRows[0].Cells[0].Value.ToString());

            TipoEvento tipoEvento = new TipoEvento()
            {
                IdTipoEvento = id_tipoEvento,
                NombreTipoEvento = tbNombre.Text,
                CodigoTipoEvento=tbCodigo.Text,
            };

            String mensaje = nTipoEvento.Modificar(tipoEvento);
            MessageBox.Show(mensaje);

            MostrarTipoEventoes(nTipoEvento.ListarTodo());
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (dgTipoEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registro a eliminar");
                return;
            }

            int id_tipoEvento = int.Parse(dgTipoEventos.SelectedRows[0].Cells[0].Value.ToString());

            String mensaje = nTipoEvento.Eliminar(id_tipoEvento);
            MessageBox.Show(mensaje);

            MostrarTipoEventoes(nTipoEvento.ListarTodo());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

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
    public partial class FormMesa : Form
    {
        private NMesa nMesa = new NMesa();
        public FormMesa()
        {
            InitializeComponent();
            MostrarMesas(nMesa.ListarTodo());
        }
        private void MostrarMesas(List<Mesa> mesas)
        {
            dgMesa.DataSource = null;
            if (mesas.Count == 0)
            {
                return;
            }
            else
            {
                dgMesa.DataSource = mesas;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == ""|| tbNumeroSillas.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }
            int nrSillas = 0;
            try
            {
                nrSillas = int.Parse(tbNumeroSillas.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ingrese los campos numéricos correctamente");
                return;
            }
            Mesa mesa = new Mesa()
            {
                NombreMesa = tbNombre.Text,
                NumeroSillas = nrSillas,
            };

            String mensaje = nMesa.Registrar(mesa);
            MessageBox.Show(mensaje);

            MostrarMesas(nMesa.ListarTodo());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgMesa.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un mesa");
                return;
            }

            int id_mesa = int.Parse(dgMesa.SelectedRows[0].Cells[0].Value.ToString());
            String mensaje = nMesa.Eliminar(id_mesa);
            MessageBox.Show(mensaje);

            MostrarMesas(nMesa.ListarTodo());
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgMesa.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un mesa");
                return;
            }

            if (tbNombre.Text == "" || tbNumeroSillas.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }
            int nrSillas = 0;
            try
            {
                nrSillas = int.Parse(tbNumeroSillas.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ingrese los campos numéricos correctamente");
                return;
            }

            int id_mesa = int.Parse(dgMesa.SelectedRows[0].Cells[0].Value.ToString());
           
            Mesa mesa = new Mesa()
            {
                // Aquí
                IdMesa = id_mesa,
                NombreMesa = tbNombre.Text,
                NumeroSillas=nrSillas,
            };

            String mensaje = nMesa.Modificar(mesa);
            MessageBox.Show(mensaje);

            MostrarMesas(nMesa.ListarTodo());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}

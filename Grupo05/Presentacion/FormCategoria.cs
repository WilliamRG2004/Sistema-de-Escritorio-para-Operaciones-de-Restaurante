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
    public partial class FormCategoria : Form
    {
        private NCategoria nCategoria = new NCategoria();

        public FormCategoria()
        {
            InitializeComponent();
            MostrarCategoriaes(nCategoria.ListarTodo());

        }
        private void MostrarCategoriaes(List<Categoria> categorias)
        {
            dgCategoria.DataSource = null;
            if (categorias.Count == 0)
            {
                return;
            }
            else
            {
                dgCategoria.DataSource = categorias;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            Categoria categoria = new Categoria()
            {
                NombreCategoria = tbNombre.Text
            };

            String mensaje = nCategoria.Registrar(categoria);
            MessageBox.Show(mensaje);

            MostrarCategoriaes(nCategoria.ListarTodo());


        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            if (dgCategoria.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registro a modificar");
                return;
            }

            int id_categoria = int.Parse(dgCategoria.SelectedRows[0].Cells[0].Value.ToString());

            Categoria categoria = new Categoria()
            {
                IdCategoria = id_categoria,
                NombreCategoria = tbNombre.Text
            };

            String mensaje = nCategoria.Modificar(categoria);
            MessageBox.Show(mensaje);

            MostrarCategoriaes(nCategoria.ListarTodo());

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgCategoria.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registro a eliminar");
                return;
            }

            int id_categoria = int.Parse(dgCategoria.SelectedRows[0].Cells[0].Value.ToString());

            String mensaje = nCategoria.Eliminar(id_categoria);
            MessageBox.Show(mensaje);

            MostrarCategoriaes(nCategoria.ListarTodo());

        }

        private void btnVerProductos_Click(object sender, EventArgs e)
        {
            if (dgCategoria.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registro ");
                return;
            }

            int id_categoria = int.Parse(dgCategoria.SelectedRows[0].Cells[0].Value.ToString());

            FormProducto form = new FormProducto( id_categoria);
            form.Show();

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close(); ;
        }
    }
}

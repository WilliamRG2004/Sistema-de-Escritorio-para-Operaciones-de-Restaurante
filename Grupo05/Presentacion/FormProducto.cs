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
    public partial class FormProducto : Form
    {
        private int id_categoria;
        private NProducto nProducto = new NProducto();
        public FormProducto(int id_categoria)
        {
            InitializeComponent();
            this.id_categoria = id_categoria;
            MostrarProductos(nProducto.ListarTodo(id_categoria));

        }
        private void MostrarProductos(List<Producto> productos)
        {
            dgProductos.DataSource = null;
            if (productos.Count == 0)
            {
                return;
            }
            else
            {
                dgProductos.DataSource = productos;
            }
        }


        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "" || tbPrecio.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            Decimal precio = 0;
            try
            {
                precio = Decimal.Parse(tbPrecio.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ingrese los campso correctamente");
                return;
            }

            Producto producto = new Producto()
            {
                NombreProducto = tbNombre.Text,
                Precio = precio,
                // Setear el FK
                IdCategoria = id_categoria
            };

            String mensaje = nProducto.Registrar(producto);
            MessageBox.Show(mensaje);

            MostrarProductos(nProducto.ListarTodo(id_categoria));


        }


        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "" || tbPrecio.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            if (dgProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registro a modificar");
                return;
            }

            Decimal precio = 0;
            try
            {
                precio = Decimal.Parse(tbPrecio.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ingrese los campso correctamente");
                return;
            }

            int id_producto = int.Parse(dgProductos.SelectedRows[0].Cells[0].Value.ToString());

            Producto producto = new Producto()
            {
                IdProducto = id_producto,
                NombreProducto = tbNombre.Text,
                Precio = precio
            };

            String mensaje = nProducto.Modificar(producto);
            MessageBox.Show(mensaje);

            MostrarProductos(nProducto.ListarTodo(id_categoria));

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registro a eliminar");
                return;
            }

            int id_producto = int.Parse(dgProductos.SelectedRows[0].Cells[0].Value.ToString());

            String mensaje = nProducto.Eliminar(id_producto);
            MessageBox.Show(mensaje);

            MostrarProductos(nProducto.ListarTodo(id_categoria));

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

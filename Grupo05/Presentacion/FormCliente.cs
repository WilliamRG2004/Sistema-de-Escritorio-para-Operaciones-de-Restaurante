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
    public partial class FormCliente : Form
    {
        private NCliente nCliente = new NCliente();
        public FormCliente()
        {
            InitializeComponent();
            MostrarClientees(nCliente.ListarTodo());
        }
        private void MostrarClientees(List<Cliente> cliente)
        {
            dgClientes.DataSource = null;
            if (cliente.Count == 0)
            {
                return;
            }
            else
            {
                dgClientes.DataSource = cliente;
            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == ""|| tbApellidoMaterno.Text == "" || tbApellidoPaterno.Text == "" ||tbTelefono.Text == "" || tbDni.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }
            

            Cliente cliente = new Cliente()
            {
                NombreCliente = tbNombre.Text,
                Apellido_Paterno=tbApellidoPaterno.Text,
                Apellido_Materno=tbApellidoMaterno.Text,
                Telefono_Cliente=tbTelefono.Text,
                Dni=tbDni.Text,
            };

            String mensaje = nCliente.Registrar(cliente);
            MessageBox.Show(mensaje);

            MostrarClientees(nCliente.ListarTodo());

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            if (tbNombre.Text == "" || tbApellidoMaterno.Text == "" || tbApellidoPaterno.Text == "" || tbTelefono.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            int id_cliente = int.Parse(dgClientes.SelectedRows[0].Cells[0].Value.ToString());

            Cliente cliente = new Cliente()
            {
                IdCliente = id_cliente,
                NombreCliente = tbNombre.Text,
                Apellido_Paterno = tbApellidoPaterno.Text,
                Apellido_Materno = tbApellidoMaterno.Text,
                Telefono_Cliente = tbTelefono.Text,
                Dni=tbDni.Text,
            };

            String mensaje = nCliente.Modificar(cliente);
            MessageBox.Show(mensaje);

            MostrarClientees(nCliente.ListarTodo());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un curso");
                return;
            }

            int id_cliente = int.Parse(dgClientes.SelectedRows[0].Cells[0].Value.ToString());
            String mensaje = nCliente.Eliminar(id_cliente);
            MessageBox.Show(mensaje);

            MostrarClientees(nCliente.ListarTodo());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

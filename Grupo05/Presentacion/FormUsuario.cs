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
    public partial class FormUsuario : Form
    {
        private NUsuario nUsuario = new NUsuario();
        public FormUsuario()
        {
            InitializeComponent();
            MostrarUsuarios(nUsuario.ListarTodo());
        }
        private void MostrarUsuarios(List<Usuario> usuarios)
        {
            dgUsuarios.DataSource = null;
            if (usuarios.Count == 0)
            {
                return;
            }
            else
            {
                dgUsuarios.DataSource = usuarios;
            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == ""|| tbLogin.Text==""|| tbPasword.Text=="")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            Usuario usuario = new Usuario()
            {
                NombreUsuario = tbNombre.Text,
                Login=tbLogin.Text,
                Pasword=tbPasword.Text,
            };

            String mensaje = nUsuario.Registrar(usuario);
            MessageBox.Show(mensaje);

            MostrarUsuarios(nUsuario.ListarTodo());
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "" || tbLogin.Text == "" || tbPasword.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }

            if (dgUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registro a modificar");
                return;
            }

            int id_usuario = int.Parse(dgUsuarios.SelectedRows[0].Cells[0].Value.ToString());

            Usuario usuario = new Usuario()
            {
                IdUsuario = id_usuario,
                NombreUsuario = tbNombre.Text,
                Login = tbLogin.Text,
                Pasword = tbPasword.Text,
            };

            String mensaje = nUsuario.Modificar(usuario);
            MessageBox.Show(mensaje);

            MostrarUsuarios(nUsuario.ListarTodo());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registro a eliminar");
                return;
            }

            int id_usuario = int.Parse(dgUsuarios.SelectedRows[0].Cells[0].Value.ToString());

            String mensaje = nUsuario.Eliminar(id_usuario);
            MessageBox.Show(mensaje);

            MostrarUsuarios(nUsuario.ListarTodo());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

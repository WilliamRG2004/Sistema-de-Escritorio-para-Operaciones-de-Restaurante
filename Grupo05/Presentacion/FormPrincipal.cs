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
    public partial class FormPrincipal : Form
    {
        private NUsuario nUsuario = new NUsuario();
        public FormPrincipal()
        {
            InitializeComponent();


        }
        private void MostrarUsuarios(List<Usuario> usuarios)
        {
            //dgVerUsuarios.DataSource = null;
            if (usuarios.Count == 0)
            {
                MessageBox.Show("Usuario y/o contraseña incorrecto");
                return;
            }
            else
            {
                Program.Globales.gintIdUsauario = usuarios.ElementAt(0).IdUsuario;
                FormMenu form=new FormMenu();
                form.Show();
            }
        }

        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            FormUsuario form = new FormUsuario();
            form.Show();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            MostrarUsuarios(nUsuario.ConsultarUsuario(tbUsuario.Text,tbContraseña.Text) );
            

        }

       

        

       

        

        
    }
}

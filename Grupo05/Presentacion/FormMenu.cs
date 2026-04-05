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
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void btnCliente_Click(object sender, EventArgs e)
        {
            FormCliente form=new FormCliente();
            form.Show();
        }

        private void btnTipoReserva_Click(object sender, EventArgs e)
        {
            FormTipoReserva form = new FormTipoReserva();
            form.Show();
        }

        private void btnReserva_Click(object sender, EventArgs e)
        {
            FormReserva form = new FormReserva();
            form.Show();
        }

        

        private void btnMesa_Click(object sender, EventArgs e)
        {
            FormMesa form = new FormMesa();
            form.Show();
        }

        private void btnTipoEvento_Click(object sender, EventArgs e)
        {
            FormTipoEventos form = new FormTipoEventos();
            form.Show();
        }

        private void btnCategoria_Click(object sender, EventArgs e)
        {
            FormCategoria form = new FormCategoria();
            form.Show();
        }

       

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();  
        }

        private void btnPedido_Click(object sender, EventArgs e)
        {
            FormPedido form = new FormPedido();
            form.Show();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            FormReportes form = new FormReportes();
            form.Show();
        }
    }
}

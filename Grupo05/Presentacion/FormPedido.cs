using Datos;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity.Core.Common.EntitySql;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FormPedido : Form
    {

        

        private NReserva  nReserva = new NReserva();
        private int idReserva = 0;

        private NCategoria nCategoria = new NCategoria();
        private int idCategoria = 0;

        private NProducto nProducto = new NProducto();

        private bool blnPedido = false;
        private bool blnProducto = false;

        private NPedido nPedido = new NPedido();


        private NUsuario nUsuario = new NUsuario();


        public FormPedido()
        {
            InitializeComponent();
            MostrarPedido(nPedido.ListarTodo());





            MostarReserva(nReserva.ListarTodo());

            idReserva = Convert.ToInt32(cbReserva.SelectedValue.ToString());

            MostrarCategoria(nCategoria.ListarTodo());
            idCategoria = Convert.ToInt32(cbCategoria.SelectedValue.ToString());
            MostrarProducto(nProducto.ListarTodo(idCategoria));

            blnPedido = true;
            blnProducto = true;
        }

        private void MostrarCategoria(List<Categoria> categorias)
        {
            cbCategoria.DataSource = null;
            if (categorias.Count == 0)
            {
                return;
            }
            else
            {
                cbCategoria.DataSource = categorias;
                cbCategoria.ValueMember = "IdCategoria";
                cbCategoria.DisplayMember = "NombreCategoria";

            }
        }
        private void MostrarProducto(List<Producto> id_categoria)
        {
            
            cbProductos.DataSource = null;
            if (id_categoria.Count == 0)
            {
                return;
            }
            else
            {
                

                DataTable ComboProducto = new DataTable();

                DataColumn ComboColumna = ComboProducto.Columns.Add("idProducto", typeof(Int32));
                ComboColumna.AllowDBNull = false;
                ComboColumna.Unique = true;

                ComboProducto.Columns.Add("NombreProducto", typeof(String));
                ComboProducto.Columns.Add("Precio", typeof(Double));

                for (Int32 i = 0; i <= id_categoria.Count-1; i++)
                {
                    ComboProducto.Rows.Add(id_categoria.ElementAt(i).IdProducto,
                        id_categoria.ElementAt(i).NombreProducto,
                        id_categoria.ElementAt(i).Precio);
                }

                cbProductos.DataSource = ComboProducto;
                cbProductos.DisplayMember = "NombreProducto";
                cbProductos.ValueMember = "idProducto";

            }

        }

        

        private void MostarReserva(List<Reserva> reservas)
        {
            cbReserva.DataSource = null;
            if (reservas.Count == 0)
            {
                return;
            }
            else
            {
                cbReserva.DataSource = reservas;
                cbReserva.DisplayMember = "NombreReserva";
                cbReserva.ValueMember = "IdReserva";
            }
        }

       
        private void MostrarPedido(List<Pedido> pedidos)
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
        private void FormPedido_Load(object sender, EventArgs e)
        {
            MostrarProducto(nProducto.ListarTodo(idCategoria));

        }
        private void cbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (blnPedido == false)
            {

                return;
            }
            else
            {
                idCategoria = int.Parse(cbCategoria.SelectedValue.ToString());
                MostrarProducto(nProducto.ListarTodo(idCategoria));

            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbReserva_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (blnPedido == false)
            {

                return;
            }
            else
            {
                idReserva = int.Parse(cbReserva.SelectedValue.ToString());

            }
        }



        private void btnAñadirAlDg_Click(object sender, EventArgs e)
        {
            string codigo = tbCodigo.Text.Trim();
            string reserva = cbReserva.Text.Trim();
            string producto = cbProductos.Text.Trim();
            string precio = tbPrecio.Text.Trim();
            string cantidad = tbCantidad.Text.Trim();
            string subtotal = (decimal.Parse(cantidad) * decimal.Parse(precio)).ToString();
            string idreserva = cbReserva.SelectedValue.ToString();
            string idproducto=cbProductos.SelectedValue.ToString();
            dgAgregarPedido.Rows.Add(new object[] {codigo,reserva,producto,cantidad,precio,subtotal,"Eliminar",idreserva,idproducto});
            
            cbProductos.Text = "";
            tbCantidad.Text = "";
            tbPrecio.Text = "";
            tbCodigo.Focus();
            cbReserva.Focus();
            cbProductos.Focus();
            tbCantidad.Focus();
            tbPrecio.Focus();

            calculartotal();


        }
        

        private void dgAgregarPedido_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dgAgregarPedido.Columns["Op"].Index)return;
            dgAgregarPedido.Rows.RemoveAt(e.RowIndex);

            calculartotal();
        }

        private void calculartotal()
        {
            decimal TOTAL = 0;
            

           foreach (DataGridViewRow dr in dgAgregarPedido.Rows)
                {
                if (dr.Cells[5].Value is null )
                {
                  
                    
                }
                else { 

                decimal sunma = decimal.Parse(dr.Cells[5].Value.ToString());
                    TOTAL += sunma;
                
                
                }
                   
                  
                lbltotal.Text = TOTAL.ToString();
            }


        }





        private void btnGenerarPedido_Click(object sender, EventArgs e)
        {
            using (DBEFEntities db=new DBEFEntities())
            {
                using (var dbContex=db.Database.BeginTransaction())
                {
                    try
                    {
                        Pedido oPedido=new Pedido();
                        oPedido.FechaPago=DateTime.Now;
                        oPedido.Total = (decimal)0.18*decimal.Parse(lbltotal.Text.ToString())+ decimal.Parse(lbltotal.Text.ToString());
                        oPedido.Codigo_Pedido = tbCodigo.Text;
                        oPedido.IdUsuario = Program.Globales.gintIdUsauario;

                        oPedido.IdReserva = int.Parse(cbReserva.SelectedValue.ToString());

                        db.Pedido.Add(oPedido);
                        db.SaveChanges();
                        
                        

                            foreach (DataGridViewRow dr in dgAgregarPedido.Rows)
                            {
                                if (dr.Cells[3].Value!=null) { 
                                PedidoDetalle oPedidoDealle = new PedidoDetalle();
                                    oPedidoDealle.Cantidad = int.Parse(dr.Cells[3].Value.ToString());
                                    oPedidoDealle.CantidadxPrecio = decimal.Parse(dr.Cells[5].Value.ToString());
                                    oPedidoDealle.IdPedido = oPedido.IdPedido;
                                    oPedidoDealle.IdProducto= int.Parse(dr.Cells[8].Value.ToString());
                                db.PedidoDetalle.Add(oPedidoDealle);
                                }
                            }
                            
                            db.SaveChanges();
                            dbContex.Commit();
                        
                        
                        
                    }
                    catch (Exception ex) { 
                    
                        dbContex.Rollback();
                    }



                }
                


            }
            MostrarPedido(nPedido.ListarTodo());



        }

        

        private void cbProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (blnProducto == false)
            {
                return;
            }
            else
            {
                DataRowView row = (cbProductos.SelectedItem as DataRowView);
                if (row != null)
                {
                    if (cbProductos.SelectedValue.ToString() == "")
                    {
                        tbPrecio.Text = string.Empty;
                    }
                    else
                    {
                        tbPrecio.Text = row[2].ToString();
                    }
                    
                }
            }

                

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgPedido.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un pedido");
                return;
            }



            
            int idpedido = int.Parse(dgPedido.Rows[0].Cells[0].Value.ToString());
            int idproducto = int.Parse(cbProductos.SelectedValue.ToString());


            String mensaje = nPedido.Desasignar(idpedido, idproducto);
            MessageBox.Show(mensaje);

            MostrarPedido(nPedido.ListarTodo());



        }

        
    }
}

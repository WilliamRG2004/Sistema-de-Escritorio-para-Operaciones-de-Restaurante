namespace Presentacion
{
    partial class FormMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnCategoria = new System.Windows.Forms.Button();
            this.btnTipoEvento = new System.Windows.Forms.Button();
            this.btnTipoReserva = new System.Windows.Forms.Button();
            this.btnCliente = new System.Windows.Forms.Button();
            this.btnMesa = new System.Windows.Forms.Button();
            this.btnReserva = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnPedido = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCategoria
            // 
            this.btnCategoria.Location = new System.Drawing.Point(635, 387);
            this.btnCategoria.Name = "btnCategoria";
            this.btnCategoria.Size = new System.Drawing.Size(100, 23);
            this.btnCategoria.TabIndex = 15;
            this.btnCategoria.Text = "Categoria";
            this.btnCategoria.UseVisualStyleBackColor = true;
            this.btnCategoria.Click += new System.EventHandler(this.btnCategoria_Click);
            // 
            // btnTipoEvento
            // 
            this.btnTipoEvento.Location = new System.Drawing.Point(635, 330);
            this.btnTipoEvento.Name = "btnTipoEvento";
            this.btnTipoEvento.Size = new System.Drawing.Size(100, 23);
            this.btnTipoEvento.TabIndex = 16;
            this.btnTipoEvento.Text = "Tipo de Evento";
            this.btnTipoEvento.UseVisualStyleBackColor = true;
            this.btnTipoEvento.Click += new System.EventHandler(this.btnTipoEvento_Click);
            // 
            // btnTipoReserva
            // 
            this.btnTipoReserva.Location = new System.Drawing.Point(635, 26);
            this.btnTipoReserva.Name = "btnTipoReserva";
            this.btnTipoReserva.Size = new System.Drawing.Size(100, 23);
            this.btnTipoReserva.TabIndex = 17;
            this.btnTipoReserva.Text = "Tipo de Reserva";
            this.btnTipoReserva.UseVisualStyleBackColor = true;
            this.btnTipoReserva.Click += new System.EventHandler(this.btnTipoReserva_Click);
            // 
            // btnCliente
            // 
            this.btnCliente.Location = new System.Drawing.Point(25, 26);
            this.btnCliente.Name = "btnCliente";
            this.btnCliente.Size = new System.Drawing.Size(100, 23);
            this.btnCliente.TabIndex = 18;
            this.btnCliente.Text = "Registrar Cliente";
            this.btnCliente.UseVisualStyleBackColor = true;
            this.btnCliente.Click += new System.EventHandler(this.btnCliente_Click);
            // 
            // btnMesa
            // 
            this.btnMesa.Location = new System.Drawing.Point(25, 360);
            this.btnMesa.Name = "btnMesa";
            this.btnMesa.Size = new System.Drawing.Size(100, 23);
            this.btnMesa.TabIndex = 20;
            this.btnMesa.Text = "Mesa";
            this.btnMesa.UseVisualStyleBackColor = true;
            this.btnMesa.Click += new System.EventHandler(this.btnMesa_Click);
            // 
            // btnReserva
            // 
            this.btnReserva.Location = new System.Drawing.Point(353, 205);
            this.btnReserva.Name = "btnReserva";
            this.btnReserva.Size = new System.Drawing.Size(100, 23);
            this.btnReserva.TabIndex = 21;
            this.btnReserva.Text = "Reserva";
            this.btnReserva.UseVisualStyleBackColor = true;
            this.btnReserva.Click += new System.EventHandler(this.btnReserva_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(353, 415);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(100, 23);
            this.btnSalir.TabIndex = 22;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnPedido
            // 
            this.btnPedido.Location = new System.Drawing.Point(353, 245);
            this.btnPedido.Name = "btnPedido";
            this.btnPedido.Size = new System.Drawing.Size(100, 23);
            this.btnPedido.TabIndex = 23;
            this.btnPedido.Text = "Pedido";
            this.btnPedido.UseVisualStyleBackColor = true;
            this.btnPedido.Click += new System.EventHandler(this.btnPedido_Click);
            // 
            // btnReportes
            // 
            this.btnReportes.Location = new System.Drawing.Point(353, 285);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(100, 23);
            this.btnReportes.TabIndex = 24;
            this.btnReportes.Text = "Reportes";
            this.btnReportes.UseVisualStyleBackColor = true;
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);
            // 
            // FormMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnReportes);
            this.Controls.Add(this.btnPedido);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnReserva);
            this.Controls.Add(this.btnMesa);
            this.Controls.Add(this.btnCliente);
            this.Controls.Add(this.btnTipoReserva);
            this.Controls.Add(this.btnTipoEvento);
            this.Controls.Add(this.btnCategoria);
            this.Name = "FormMenu";
            this.Text = "FormMenu";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnCategoria;
        private System.Windows.Forms.Button btnTipoEvento;
        private System.Windows.Forms.Button btnTipoReserva;
        private System.Windows.Forms.Button btnCliente;
        private System.Windows.Forms.Button btnMesa;
        private System.Windows.Forms.Button btnReserva;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnPedido;
        private System.Windows.Forms.Button btnReportes;
    }
}
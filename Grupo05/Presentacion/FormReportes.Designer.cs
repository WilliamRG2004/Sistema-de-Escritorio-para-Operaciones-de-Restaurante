namespace Presentacion
{
    partial class FormReportes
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
            this.dtgBuscar = new System.Windows.Forms.DataGridView();
            this.tbBuscarpedidoUsuario = new System.Windows.Forms.TextBox();
            this.btnBuscarpedidoUsuario = new System.Windows.Forms.Button();
            this.btnSalirreportes = new System.Windows.Forms.Button();
            this.tbReservaxnombrecliente = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnReservaxnombrecliente = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbTipoEvento = new System.Windows.Forms.TextBox();
            this.btnNombreCliente = new System.Windows.Forms.Button();
            this.tbBuscarCliente = new System.Windows.Forms.TextBox();
            this.btnTipoEve = new System.Windows.Forms.Button();
            this.dgPedido = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dtgBuscar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgPedido)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgBuscar
            // 
            this.dtgBuscar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgBuscar.Location = new System.Drawing.Point(343, 12);
            this.dtgBuscar.Name = "dtgBuscar";
            this.dtgBuscar.Size = new System.Drawing.Size(516, 199);
            this.dtgBuscar.TabIndex = 0;
            // 
            // tbBuscarpedidoUsuario
            // 
            this.tbBuscarpedidoUsuario.Location = new System.Drawing.Point(119, 305);
            this.tbBuscarpedidoUsuario.Name = "tbBuscarpedidoUsuario";
            this.tbBuscarpedidoUsuario.Size = new System.Drawing.Size(191, 20);
            this.tbBuscarpedidoUsuario.TabIndex = 1;
            // 
            // btnBuscarpedidoUsuario
            // 
            this.btnBuscarpedidoUsuario.Location = new System.Drawing.Point(134, 331);
            this.btnBuscarpedidoUsuario.Name = "btnBuscarpedidoUsuario";
            this.btnBuscarpedidoUsuario.Size = new System.Drawing.Size(171, 38);
            this.btnBuscarpedidoUsuario.TabIndex = 2;
            this.btnBuscarpedidoUsuario.Text = "Buscar pedidos realizados por Usuario";
            this.btnBuscarpedidoUsuario.UseVisualStyleBackColor = true;
            this.btnBuscarpedidoUsuario.Click += new System.EventHandler(this.btnBuscarpedidoUsuario_Click);
            // 
            // btnSalirreportes
            // 
            this.btnSalirreportes.Location = new System.Drawing.Point(403, 595);
            this.btnSalirreportes.Name = "btnSalirreportes";
            this.btnSalirreportes.Size = new System.Drawing.Size(75, 23);
            this.btnSalirreportes.TabIndex = 5;
            this.btnSalirreportes.Text = "Salir";
            this.btnSalirreportes.UseVisualStyleBackColor = true;
            // 
            // tbReservaxnombrecliente
            // 
            this.tbReservaxnombrecliente.Location = new System.Drawing.Point(129, 21);
            this.tbReservaxnombrecliente.Name = "tbReservaxnombrecliente";
            this.tbReservaxnombrecliente.Size = new System.Drawing.Size(191, 20);
            this.tbReservaxnombrecliente.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Nombre del cliente";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btnReservaxnombrecliente
            // 
            this.btnReservaxnombrecliente.Location = new System.Drawing.Point(129, 47);
            this.btnReservaxnombrecliente.Name = "btnReservaxnombrecliente";
            this.btnReservaxnombrecliente.Size = new System.Drawing.Size(191, 23);
            this.btnReservaxnombrecliente.TabIndex = 9;
            this.btnReservaxnombrecliente.Text = "Buscar Cliente";
            this.btnReservaxnombrecliente.UseVisualStyleBackColor = true;
            this.btnReservaxnombrecliente.Click += new System.EventHandler(this.btnReservaxnombrecliente_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(97, 409);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(139, 23);
            this.btnBuscar.TabIndex = 32;
            this.btnBuscar.Text = "Ordenar por precio";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 308);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Nombre de usuario";
            // 
            // tbTipoEvento
            // 
            this.tbTipoEvento.Location = new System.Drawing.Point(14, 83);
            this.tbTipoEvento.Name = "tbTipoEvento";
            this.tbTipoEvento.Size = new System.Drawing.Size(191, 20);
            this.tbTipoEvento.TabIndex = 33;
            // 
            // btnNombreCliente
            // 
            this.btnNombreCliente.Location = new System.Drawing.Point(166, 181);
            this.btnNombreCliente.Name = "btnNombreCliente";
            this.btnNombreCliente.Size = new System.Drawing.Size(161, 39);
            this.btnNombreCliente.TabIndex = 37;
            this.btnNombreCliente.Text = "Buscar reserva por nombre cliente";
            this.btnNombreCliente.UseVisualStyleBackColor = true;
            this.btnNombreCliente.Click += new System.EventHandler(this.btnNombreCliente_Click);
            // 
            // tbBuscarCliente
            // 
            this.tbBuscarCliente.Location = new System.Drawing.Point(166, 155);
            this.tbBuscarCliente.Name = "tbBuscarCliente";
            this.tbBuscarCliente.Size = new System.Drawing.Size(161, 20);
            this.tbBuscarCliente.TabIndex = 36;
            // 
            // btnTipoEve
            // 
            this.btnTipoEve.Location = new System.Drawing.Point(14, 109);
            this.btnTipoEve.Name = "btnTipoEve";
            this.btnTipoEve.Size = new System.Drawing.Size(188, 31);
            this.btnTipoEve.TabIndex = 38;
            this.btnTipoEve.Text = "Buscar Tipo Evento";
            this.btnTipoEve.UseVisualStyleBackColor = true;
            this.btnTipoEve.Click += new System.EventHandler(this.btnTipoEve_Click);
            // 
            // dgPedido
            // 
            this.dgPedido.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgPedido.Location = new System.Drawing.Point(343, 276);
            this.dgPedido.Name = "dgPedido";
            this.dgPedido.Size = new System.Drawing.Size(516, 180);
            this.dgPedido.TabIndex = 39;
            // 
            // FormReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(883, 668);
            this.Controls.Add(this.dgPedido);
            this.Controls.Add(this.btnTipoEve);
            this.Controls.Add(this.btnNombreCliente);
            this.Controls.Add(this.tbBuscarCliente);
            this.Controls.Add(this.tbTipoEvento);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnReservaxnombrecliente);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbReservaxnombrecliente);
            this.Controls.Add(this.btnSalirreportes);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnBuscarpedidoUsuario);
            this.Controls.Add(this.tbBuscarpedidoUsuario);
            this.Controls.Add(this.dtgBuscar);
            this.Name = "FormReportes";
            this.Text = "FormReportes";
            ((System.ComponentModel.ISupportInitialize)(this.dtgBuscar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgPedido)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgBuscar;
        private System.Windows.Forms.TextBox tbBuscarpedidoUsuario;
        private System.Windows.Forms.Button btnBuscarpedidoUsuario;
        private System.Windows.Forms.Button btnSalirreportes;
        private System.Windows.Forms.TextBox tbReservaxnombrecliente;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnReservaxnombrecliente;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbTipoEvento;
        private System.Windows.Forms.Button btnNombreCliente;
        private System.Windows.Forms.TextBox tbBuscarCliente;
        private System.Windows.Forms.Button btnTipoEve;
        private System.Windows.Forms.DataGridView dgPedido;
    }
}
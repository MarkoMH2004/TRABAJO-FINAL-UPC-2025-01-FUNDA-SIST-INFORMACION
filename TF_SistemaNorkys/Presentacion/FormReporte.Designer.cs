namespace Presentacion
{
    partial class FormReporte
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormReporte));
            this.label1 = new System.Windows.Forms.Label();
            this.btnListarPedidosPorDelivery = new System.Windows.Forms.Button();
            this.btnListarProductoPorProveedor = new System.Windows.Forms.Button();
            this.btnOrdenarProductoPorPrecioAscendente = new System.Windows.Forms.Button();
            this.btnBuscarPedidosPorCliente = new System.Windows.Forms.Button();
            this.btnLimpiarTabla = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.dgReportes = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.cbClientes = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbProveedorBuscar = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgReportes)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(17, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Reportes";
            // 
            // btnListarPedidosPorDelivery
            // 
            this.btnListarPedidosPorDelivery.BackColor = System.Drawing.Color.ForestGreen;
            this.btnListarPedidosPorDelivery.ForeColor = System.Drawing.Color.White;
            this.btnListarPedidosPorDelivery.Location = new System.Drawing.Point(22, 58);
            this.btnListarPedidosPorDelivery.Name = "btnListarPedidosPorDelivery";
            this.btnListarPedidosPorDelivery.Size = new System.Drawing.Size(199, 43);
            this.btnListarPedidosPorDelivery.TabIndex = 1;
            this.btnListarPedidosPorDelivery.Text = "Listar los pedidos hechos por delivery";
            this.btnListarPedidosPorDelivery.UseVisualStyleBackColor = false;
            this.btnListarPedidosPorDelivery.Click += new System.EventHandler(this.btnListarPedidosPorDelivery_Click);
            // 
            // btnListarProductoPorProveedor
            // 
            this.btnListarProductoPorProveedor.BackColor = System.Drawing.Color.ForestGreen;
            this.btnListarProductoPorProveedor.ForeColor = System.Drawing.Color.White;
            this.btnListarProductoPorProveedor.Location = new System.Drawing.Point(22, 107);
            this.btnListarProductoPorProveedor.Name = "btnListarProductoPorProveedor";
            this.btnListarProductoPorProveedor.Size = new System.Drawing.Size(199, 43);
            this.btnListarProductoPorProveedor.TabIndex = 2;
            this.btnListarProductoPorProveedor.Text = "Listar por productos por proveedor";
            this.btnListarProductoPorProveedor.UseVisualStyleBackColor = false;
            this.btnListarProductoPorProveedor.Click += new System.EventHandler(this.btnListarProductoPorProveedor_Click);
            // 
            // btnOrdenarProductoPorPrecioAscendente
            // 
            this.btnOrdenarProductoPorPrecioAscendente.BackColor = System.Drawing.Color.ForestGreen;
            this.btnOrdenarProductoPorPrecioAscendente.ForeColor = System.Drawing.Color.White;
            this.btnOrdenarProductoPorPrecioAscendente.Location = new System.Drawing.Point(22, 193);
            this.btnOrdenarProductoPorPrecioAscendente.Name = "btnOrdenarProductoPorPrecioAscendente";
            this.btnOrdenarProductoPorPrecioAscendente.Size = new System.Drawing.Size(199, 43);
            this.btnOrdenarProductoPorPrecioAscendente.TabIndex = 3;
            this.btnOrdenarProductoPorPrecioAscendente.Text = "Ordenar los productos por precio ascendente";
            this.btnOrdenarProductoPorPrecioAscendente.UseVisualStyleBackColor = false;
            this.btnOrdenarProductoPorPrecioAscendente.Click += new System.EventHandler(this.btnOrdenarProductoPorPrecioAscendente_Click);
            // 
            // btnBuscarPedidosPorCliente
            // 
            this.btnBuscarPedidosPorCliente.BackColor = System.Drawing.Color.ForestGreen;
            this.btnBuscarPedidosPorCliente.ForeColor = System.Drawing.Color.White;
            this.btnBuscarPedidosPorCliente.Location = new System.Drawing.Point(22, 242);
            this.btnBuscarPedidosPorCliente.Name = "btnBuscarPedidosPorCliente";
            this.btnBuscarPedidosPorCliente.Size = new System.Drawing.Size(199, 43);
            this.btnBuscarPedidosPorCliente.TabIndex = 4;
            this.btnBuscarPedidosPorCliente.Text = "Buscar pedidos por cliente";
            this.btnBuscarPedidosPorCliente.UseVisualStyleBackColor = false;
            this.btnBuscarPedidosPorCliente.Click += new System.EventHandler(this.btnBuscarPedidosPorCliente_Click);
            // 
            // btnLimpiarTabla
            // 
            this.btnLimpiarTabla.BackColor = System.Drawing.Color.ForestGreen;
            this.btnLimpiarTabla.ForeColor = System.Drawing.Color.White;
            this.btnLimpiarTabla.Location = new System.Drawing.Point(579, 308);
            this.btnLimpiarTabla.Name = "btnLimpiarTabla";
            this.btnLimpiarTabla.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiarTabla.TabIndex = 5;
            this.btnLimpiarTabla.Text = "Limpiar tabla";
            this.btnLimpiarTabla.UseVisualStyleBackColor = false;
            this.btnLimpiarTabla.Click += new System.EventHandler(this.btnLimpiarTabla_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.ForestGreen;
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(679, 308);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 6;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // dgReportes
            // 
            this.dgReportes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgReportes.Location = new System.Drawing.Point(250, 16);
            this.dgReportes.Name = "dgReportes";
            this.dgReportes.Size = new System.Drawing.Size(504, 286);
            this.dgReportes.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(19, 308);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Seleccione un cliente:";
            // 
            // cbClientes
            // 
            this.cbClientes.FormattingEnabled = true;
            this.cbClientes.Location = new System.Drawing.Point(137, 305);
            this.cbClientes.Name = "cbClientes";
            this.cbClientes.Size = new System.Drawing.Size(84, 21);
            this.cbClientes.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(19, 163);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Escriba Proveedor:";
            // 
            // tbProveedorBuscar
            // 
            this.tbProveedorBuscar.Location = new System.Drawing.Point(121, 160);
            this.tbProveedorBuscar.Name = "tbProveedorBuscar";
            this.tbProveedorBuscar.Size = new System.Drawing.Size(100, 20);
            this.tbProveedorBuscar.TabIndex = 11;
            // 
            // FormReporte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(765, 343);
            this.Controls.Add(this.tbProveedorBuscar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbClientes);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgReportes);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnLimpiarTabla);
            this.Controls.Add(this.btnBuscarPedidosPorCliente);
            this.Controls.Add(this.btnOrdenarProductoPorPrecioAscendente);
            this.Controls.Add(this.btnListarProductoPorProveedor);
            this.Controls.Add(this.btnListarPedidosPorDelivery);
            this.Controls.Add(this.label1);
            this.Name = "FormReporte";
            this.Text = "FormReporte";
            ((System.ComponentModel.ISupportInitialize)(this.dgReportes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnListarPedidosPorDelivery;
        private System.Windows.Forms.Button btnListarProductoPorProveedor;
        private System.Windows.Forms.Button btnOrdenarProductoPorPrecioAscendente;
        private System.Windows.Forms.Button btnBuscarPedidosPorCliente;
        private System.Windows.Forms.Button btnLimpiarTabla;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.DataGridView dgReportes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbClientes;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbProveedorBuscar;
    }
}
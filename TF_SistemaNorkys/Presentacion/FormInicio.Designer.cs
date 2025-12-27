namespace Presentacion
{
    partial class FormInicio
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInicio));
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnRegistrarCliente = new System.Windows.Forms.Button();
            this.btnRegistrarEmpleado = new System.Windows.Forms.Button();
            this.btnRegistrarPedido = new System.Windows.Forms.Button();
            this.btnIngresarProductos = new System.Windows.Forms.Button();
            this.btnAdministrarInventario = new System.Windows.Forms.Button();
            this.btnVerReportes = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(160, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(198, 29);
            this.label1.TabIndex = 7;
            this.label1.Text = "Menú Principal";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(404, 8);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(104, 31);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // btnRegistrarCliente
            // 
            this.btnRegistrarCliente.BackColor = System.Drawing.Color.ForestGreen;
            this.btnRegistrarCliente.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarCliente.Location = new System.Drawing.Point(72, 84);
            this.btnRegistrarCliente.Margin = new System.Windows.Forms.Padding(2);
            this.btnRegistrarCliente.Name = "btnRegistrarCliente";
            this.btnRegistrarCliente.Size = new System.Drawing.Size(179, 26);
            this.btnRegistrarCliente.TabIndex = 0;
            this.btnRegistrarCliente.Text = "Registrar clientes";
            this.btnRegistrarCliente.UseVisualStyleBackColor = false;
            this.btnRegistrarCliente.Click += new System.EventHandler(this.btnRegistrarCliente_Click);
            // 
            // btnRegistrarEmpleado
            // 
            this.btnRegistrarEmpleado.BackColor = System.Drawing.Color.ForestGreen;
            this.btnRegistrarEmpleado.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarEmpleado.Location = new System.Drawing.Point(72, 114);
            this.btnRegistrarEmpleado.Margin = new System.Windows.Forms.Padding(2);
            this.btnRegistrarEmpleado.Name = "btnRegistrarEmpleado";
            this.btnRegistrarEmpleado.Size = new System.Drawing.Size(179, 26);
            this.btnRegistrarEmpleado.TabIndex = 1;
            this.btnRegistrarEmpleado.Text = "Registrar empleados";
            this.btnRegistrarEmpleado.UseVisualStyleBackColor = false;
            this.btnRegistrarEmpleado.Click += new System.EventHandler(this.btnRegistrarEmpleado_Click);
            // 
            // btnRegistrarPedido
            // 
            this.btnRegistrarPedido.BackColor = System.Drawing.Color.ForestGreen;
            this.btnRegistrarPedido.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarPedido.Location = new System.Drawing.Point(72, 144);
            this.btnRegistrarPedido.Margin = new System.Windows.Forms.Padding(2);
            this.btnRegistrarPedido.Name = "btnRegistrarPedido";
            this.btnRegistrarPedido.Size = new System.Drawing.Size(179, 26);
            this.btnRegistrarPedido.TabIndex = 5;
            this.btnRegistrarPedido.Text = "Registrar pedido";
            this.btnRegistrarPedido.UseVisualStyleBackColor = false;
            this.btnRegistrarPedido.Click += new System.EventHandler(this.btnRegistrarPedido_Click);
            // 
            // btnIngresarProductos
            // 
            this.btnIngresarProductos.BackColor = System.Drawing.Color.ForestGreen;
            this.btnIngresarProductos.ForeColor = System.Drawing.Color.White;
            this.btnIngresarProductos.Location = new System.Drawing.Point(267, 84);
            this.btnIngresarProductos.Margin = new System.Windows.Forms.Padding(2);
            this.btnIngresarProductos.Name = "btnIngresarProductos";
            this.btnIngresarProductos.Size = new System.Drawing.Size(179, 26);
            this.btnIngresarProductos.TabIndex = 12;
            this.btnIngresarProductos.Text = "Ingresar productos";
            this.btnIngresarProductos.UseVisualStyleBackColor = false;
            this.btnIngresarProductos.Click += new System.EventHandler(this.btnIngresarProductos_Click);
            // 
            // btnAdministrarInventario
            // 
            this.btnAdministrarInventario.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAdministrarInventario.ForeColor = System.Drawing.Color.White;
            this.btnAdministrarInventario.Location = new System.Drawing.Point(267, 114);
            this.btnAdministrarInventario.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdministrarInventario.Name = "btnAdministrarInventario";
            this.btnAdministrarInventario.Size = new System.Drawing.Size(179, 26);
            this.btnAdministrarInventario.TabIndex = 13;
            this.btnAdministrarInventario.Text = "Administrar inventario";
            this.btnAdministrarInventario.UseVisualStyleBackColor = false;
            this.btnAdministrarInventario.Click += new System.EventHandler(this.btnAdministrarInventario_Click);
            // 
            // btnVerReportes
            // 
            this.btnVerReportes.BackColor = System.Drawing.Color.ForestGreen;
            this.btnVerReportes.ForeColor = System.Drawing.Color.White;
            this.btnVerReportes.Location = new System.Drawing.Point(267, 144);
            this.btnVerReportes.Margin = new System.Windows.Forms.Padding(2);
            this.btnVerReportes.Name = "btnVerReportes";
            this.btnVerReportes.Size = new System.Drawing.Size(179, 26);
            this.btnVerReportes.TabIndex = 14;
            this.btnVerReportes.Text = "Reportes";
            this.btnVerReportes.UseVisualStyleBackColor = false;
            this.btnVerReportes.Click += new System.EventHandler(this.btnVerReportes_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.ForestGreen;
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(421, 185);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(87, 26);
            this.btnSalir.TabIndex = 15;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FormInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(516, 223);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnVerReportes);
            this.Controls.Add(this.btnAdministrarInventario);
            this.Controls.Add(this.btnIngresarProductos);
            this.Controls.Add(this.btnRegistrarPedido);
            this.Controls.Add(this.btnRegistrarEmpleado);
            this.Controls.Add(this.btnRegistrarCliente);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "FormInicio";
            this.Text = "Inicio";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnRegistrarCliente;
        private System.Windows.Forms.Button btnRegistrarEmpleado;
        private System.Windows.Forms.Button btnRegistrarPedido;
        private System.Windows.Forms.Button btnIngresarProductos;
        private System.Windows.Forms.Button btnAdministrarInventario;
        private System.Windows.Forms.Button btnVerReportes;
        private System.Windows.Forms.Button btnSalir;
    }
}


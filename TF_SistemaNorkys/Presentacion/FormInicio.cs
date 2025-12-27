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
    public partial class FormInicio : Form
    {
        public FormInicio()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            FormCierre form = new FormCierre();
            form.Show();
            
        }

        private void btnRegistrarEmpleado_Click(object sender, EventArgs e)
        {
            FormEmpleado form = new FormEmpleado();
            form.Show();
        }

        private void btnIngresarProductos_Click(object sender, EventArgs e)
        {
            FormProducto form = new FormProducto();
            form.Show();
        }

        private void btnAdministrarInventario_Click(object sender, EventArgs e)
        {
            FormInventario form = new FormInventario();
            form.Show();
        }

        private void btnRegistrarPedido_Click(object sender, EventArgs e)
        {
            FormVentas form = new FormVentas();
            form.Show();
        }

        private void btnVerReportes_Click(object sender, EventArgs e)
        {
            FormReporte form = new FormReporte();
            form.Show();
        }

        private void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            FormCliente form = new FormCliente();
            form.Show();
        }
    }
}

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
    public partial class FormDetalleVenta : Form
    {
        private NDetalleVenta nDetalleVenta = new NDetalleVenta();

        public FormDetalleVenta()
        {
            InitializeComponent();
            CargarDetalleVentas();
        }

        private void CargarDetalleVentas()
        {
            var lista = nDetalleVenta.ListarDetalleVentas();
            dgDetalleVenta.DataSource = null;
            dgDetalleVenta.DataSource = lista;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

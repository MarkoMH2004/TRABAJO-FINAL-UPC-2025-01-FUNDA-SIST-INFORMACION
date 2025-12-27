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
    public partial class FormModificarProducto : Form
    {
        private NEmpleado nEmpleado = new NEmpleado();
        private NProducto nProducto = new NProducto();
        private Producto producto = new Producto();
        public FormModificarProducto(Producto producto)
        {
            InitializeComponent();
            this.producto = producto;
            Llenar_campos(this.producto);
            CargarEmpleados(nEmpleado.ListarTodo());
        }

        private void CargarEmpleados(List<Empleado> empleados)
        {
            cbUsuarioModificacion.DataSource = null;
            cbUsuarioModificacion.Items.Clear();

            cbUsuarioModificacion.DataSource = empleados;
            cbUsuarioModificacion.DisplayMember = "Nombre";
            cbUsuarioModificacion.ValueMember = "EmpleadoId";
        }

        private void Llenar_campos(Producto producto)
        {
            tbNombre.Text = producto.Nombre;
            tbCategoria.Text = producto.Categoria;
            dtpFechaVencimiento.Value = producto.FechaVencimiento;
            tbPrecio.Text = producto.Precio + "";
            cbUsuarioModificacion.SelectedItem = producto.Empleado;

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "" || tbCategoria.Text == "" || tbPrecio.Text == "" || cbUsuarioModificacion.SelectedIndex < 0)
            {
                MessageBox.Show("Ingrese todos los campos.");
                return;
            }

            Producto producto = new Producto()
            {
                ProductoId = this.producto.ProductoId,
                Nombre = tbNombre.Text,
                Categoria = tbCategoria.Text,
                FechaVencimiento = dtpFechaVencimiento.Value,
                Precio = float.Parse(tbPrecio.Text),
                EmpleadoId = ((Empleado)cbUsuarioModificacion.SelectedItem).EmpleadoId
            };

            String mensaje = nProducto.Editar(producto);
            MessageBox.Show(mensaje);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

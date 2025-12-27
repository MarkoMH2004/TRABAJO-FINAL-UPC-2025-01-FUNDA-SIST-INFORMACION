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
    public partial class FormInventario : Form
    {
        private NInventario ninventario = new NInventario();
        private NProducto nproducto = new NProducto();
        private NEmpleado nempleado = new NEmpleado();
        public FormInventario()
        {
            InitializeComponent();
            MostrarProductos(nproducto.ListarTodo());
            MostrarInventario(ninventario.ListarTodo());
            CargarEmpleados(nempleado.ListarTodo());
        }

        private void CargarEmpleados(List<Empleado> empleados)
        {
            cbUsuarioRegistro.DataSource = null;
            cbUsuarioRegistro.Items.Clear();

            cbUsuarioRegistro.DataSource = empleados;
            cbUsuarioRegistro.DisplayMember = "Nombre";
            cbUsuarioRegistro.ValueMember = "EmpleadoId";
        }

        private void MostrarProductos(List<Producto> productos)
        {
            cbProducto.DataSource = null;
            if (productos.Count != 0)
            {
                cbProducto.DataSource = productos;
                cbProducto.ValueMember = "ProductoId";
                cbProducto.DisplayMember = "Nombre";
            }
        }

        private void MostrarInventario(List<Inventario> inventarios)
        {
            dgInventario.DataSource = null;
            if (inventarios.Count != 0)
            {
                dgInventario.DataSource = inventarios;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {

            if (cbProducto.SelectedIndex < 0 || tbStock.Text == "" || tbPrecioCompra.Text == "" || tbPrecioVenta.Text == "" || tbLote.Text == "" || tbProveedor.Text == "" || tbUbicacionAlmacen.Text == "" || cbUsuarioRegistro.SelectedIndex < 0)
            {
                MessageBox.Show("Ingrese datos validos");
                return;
            }

            Inventario inventarios = new Inventario()
            {
                ProductoId = ((Producto)cbProducto.SelectedItem).ProductoId,
                Stock = int.Parse(tbStock.Text),
                PrecioCompra = double.Parse(tbPrecioCompra.Text),
                PrecioVenta = double.Parse(tbPrecioVenta.Text),
                Lote = int.Parse(tbLote.Text),
                Proveedor = tbProveedor.Text,
                UbicacionAlmacen = tbUbicacionAlmacen.Text,
                EmpleadoId = ((Empleado)cbUsuarioRegistro.SelectedItem).EmpleadoId

            };
            String mensaje = ninventario.Registrar(inventarios);
            MessageBox.Show(mensaje);
            MostrarInventario(ninventario.ListarTodo());
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgInventario.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un registro del inventario");
                return;
            }
            int inventarioId = int.Parse(dgInventario.SelectedRows[0].Cells[0].Value.ToString());
            Inventario inventario = ninventario.BuscarPorId(inventarioId);
            if (inventario == null)
            {
                MessageBox.Show("El inventario no existe o fue eliminado.");
                return;
            }
            FormModificarInventario form = new FormModificarInventario(inventario); 
            form.ShowDialog();
            MostrarInventario(ninventario.ListarTodo());

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

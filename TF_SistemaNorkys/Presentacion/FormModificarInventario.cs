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
    public partial class FormModificarInventario : Form
    {
        private NInventario ninventario = new NInventario();
        private NProducto nproducto = new NProducto();
        private NEmpleado nempleado = new NEmpleado();
        private Inventario inventario;

        public FormModificarInventario(Inventario inventario)
        {
            InitializeComponent();
            this.inventario = inventario;
            CargarProductos(nproducto.ListarTodo());
            CargarEmpleados(nempleado.ListarTodo());
            LlenarCampos(this.inventario);
        }

        private void CargarProductos(List<Producto> productos)
        {
            cbProducto.DataSource = null;
            cbProducto.Items.Clear();
            cbProducto.DataSource = productos;
            cbProducto.DisplayMember = "Nombre";
            cbProducto.ValueMember = "ProductoId";
        }

        private void CargarEmpleados(List<Empleado> empleados)
        {
            cbUsuarioModificacion.DataSource = null;
            cbUsuarioModificacion.Items.Clear();
            cbUsuarioModificacion.DataSource = empleados;
            cbUsuarioModificacion.DisplayMember = "Nombre";
            cbUsuarioModificacion.ValueMember = "EmpleadoId";
        }

        private void LlenarCampos(Inventario inventario)
        {
            cbProducto.SelectedValue = inventario.ProductoId;
            tbStock.Text = inventario.Stock.ToString();
            tbPrecioCompra.Text = inventario.PrecioCompra.ToString("F2");
            tbPrecioVenta.Text = inventario.PrecioVenta.ToString("F2");
            tbLote.Text = inventario.Lote.ToString();
            tbProveedor.Text = inventario.Proveedor;
            tbUbicacionAlmacen.Text = inventario.UbicacionAlmacen;
            cbUsuarioModificacion.SelectedValue = inventario.EmpleadoId;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (cbProducto.SelectedIndex < 0 || tbStock.Text == "" || tbPrecioCompra.Text == "" ||
                tbPrecioVenta.Text == "" || tbLote.Text == "" || tbProveedor.Text == "" ||
                tbUbicacionAlmacen.Text == "" || cbUsuarioModificacion.SelectedIndex < 0)
            {
                MessageBox.Show("Ingrese datos válidos");
                return;
            }

            Inventario inventarioModificado = new Inventario()
            {
                InventarioId = this.inventario.InventarioId,
                ProductoId = ((Producto)cbProducto.SelectedItem).ProductoId,
                Stock = int.Parse(tbStock.Text),
                PrecioCompra = double.Parse(tbPrecioCompra.Text),
                PrecioVenta = double.Parse(tbPrecioVenta.Text),
                Lote = int.Parse(tbLote.Text),
                Proveedor = tbProveedor.Text,
                UbicacionAlmacen = tbUbicacionAlmacen.Text,
                EmpleadoId = ((Empleado)cbUsuarioModificacion.SelectedItem).EmpleadoId
            };

            string mensaje = ninventario.Editar(inventarioModificado);
            MessageBox.Show(mensaje);
            this.Close();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

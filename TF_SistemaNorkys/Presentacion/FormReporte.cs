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
    public partial class FormReporte : Form
    {
        private NVenta nVenta = new NVenta();
        private NCliente nCliente = new NCliente();

        private NProducto nProducto = new NProducto();
        public FormReporte()
        {
            InitializeComponent();
            CargarClientes();
        }
        private void CargarClientes()
        {
            var clientes = nCliente.ListarTodo();
            cbClientes.DataSource = null;
            cbClientes.Items.Clear();
            cbClientes.DataSource = clientes;
            cbClientes.DisplayMember = "Nombre";
            cbClientes.ValueMember = "ClienteId";
            cbClientes.SelectedIndex = -1;
        }

        private void MostrarInventario(List<Inventario> inventarios)
        {
            dgReportes.DataSource = null;

            if (inventarios == null || inventarios.Count == 0)
            {
                MessageBox.Show("No hay registros para mostrar.");
                return;
            }

            dgReportes.DataSource = inventarios.Select(i => new
            {
                i.InventarioId,
                Producto = i.Producto.Nombre,
                i.Stock,
                PrecioCompra = i.PrecioCompra.ToString("F2"),
                PrecioVenta = i.PrecioVenta.ToString("F2"),
                i.Lote,
                i.Proveedor,
                i.UbicacionAlmacen,
                Empleado = i.Empleado.Nombre + " " + i.Empleado.Apellido,
                Estado = i.Estado ? "Activo" : "Inactivo"
            }).ToList();
        }

        private void MostrarProductos(List<Producto> productos)
        {
            dgReportes.DataSource = null;
            if (productos == null || productos.Count == 0)
            {
                MessageBox.Show("No hay productos para mostrar.");
                return;
            }

            dgReportes.DataSource = productos.Select(p => new
            {
                p.ProductoId,
                p.Nombre,
                p.Categoria,
                FechaVencimiento = p.FechaVencimiento.ToShortDateString(),
                Precio = p.Precio.ToString("F2"),
                FechaRegistro = p.FechaRegistro.ToShortDateString(),
                Empleado = p.Empleado.Nombre + " " + p.Empleado.Apellido,
                FechaModificacion = p.FechaModificacion.ToShortDateString(),
                Estado = p.Estado ? "Activo" : "Inactivo"
            }).ToList();
        }

        private void MostrarVentas(List<Venta> ventas)
        {
            dgReportes.DataSource = null;
            if (ventas == null || ventas.Count == 0)
            {
                MessageBox.Show("No hay ventas para mostrar.");
                return;
            }

            dgReportes.DataSource = ventas.Select(v => new
            {
                v.VentaId,
                Cliente = v.Cliente.Nombre + " " + v.Cliente.Apellido,
                Empleado = v.Empleado.Nombre + " " + v.Empleado.Apellido,
                Producto = v.Producto.Nombre,
                v.Cantidad,
                FechaVenta = v.FechaVenta.ToShortDateString(),
                v.TipoEntrega,
                MontoTotal = v.MontoTotal.ToString("F2")
            }).ToList();
        }


        private void btnListarPedidosPorDelivery_Click(object sender, EventArgs e)
        {
            var pedidosDelivery = nVenta.ListarPorTipoEntrega("Delivery");
            MostrarVentas(pedidosDelivery);
        }

        private void btnListarProductoPorProveedor_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(tbProveedorBuscar.Text))
            {
                MessageBox.Show("Ingrese un proveedor para buscar.");
                return;
            }

            string proveedor = tbProveedorBuscar.Text.Trim();
            NInventario ninventario = new NInventario();
            var lista = ninventario.ListarPorProveedor(proveedor);
            MostrarInventario(lista);
        }

        private void btnOrdenarProductoPorPrecioAscendente_Click(object sender, EventArgs e)
        {
            var productosOrdenados = nProducto.ListarOrdenadoPorPrecio();
            MostrarProductos(productosOrdenados);
        }

        private void btnBuscarPedidosPorCliente_Click(object sender, EventArgs e)
        {
            if (cbClientes.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            int clienteId = (int)cbClientes.SelectedValue;
            var ventasCliente = nVenta.BuscarPorCliente(clienteId);
            MostrarVentas(ventasCliente);
        }

        private void btnLimpiarTabla_Click(object sender, EventArgs e)
        {
            dgReportes.DataSource = null;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using Datos;
using Negocio;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FormVentas : Form
    {
        private NVenta nventa = new NVenta();
        private NEmpleado nempleado = new NEmpleado();
        private NCliente ncliente = new NCliente();
        private NProducto nproducto = new NProducto();
        public FormVentas()
        {
            InitializeComponent();
            MostrarCliente(ncliente.ListarTodo());
            MostrarEmpleado(nempleado.ListarTodo());
            MostrarProductos(nproducto.ListarTodo());
            MostrarVenta(nventa.ListarTodo());
        }
        private void MostrarCliente(List<Cliente> clientes)
        {
            cbCliente.DataSource = null;
            if (clientes.Count != 0)
            {
                cbCliente.DataSource = clientes;
                cbCliente.ValueMember = "ClienteId";
                cbCliente.DisplayMember = "Nombre";
            }
        }
        private void MostrarEmpleado(List<Empleado> empleados)
        {
            cbEmpleado.DataSource = null;
            if (empleados.Count != 0)
            {
                cbEmpleado.DataSource = empleados;
                cbEmpleado.ValueMember = "EmpleadoId";
                cbEmpleado.DisplayMember = "Nombre";
            }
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

        private void MostrarVenta(List<Venta> ventas)
        {
            dgPedidos.DataSource = null;
            if (ventas.Count != 0)
            {
                dgPedidos.DataSource = ventas;
            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cbCliente.Text == "" || cbEmpleado.Text == "" || cbProducto.Text == "" || tbCantidad.Text == "" || dtpFechaVenta.Text == "" || cbTipoEntrega.Text == "")
            {
                MessageBox.Show("Ingrese datos validos");
                return;
            }
            int clienteid = int.Parse(cbCliente.SelectedValue.ToString());
            int empleadoid = int.Parse(cbEmpleado.SelectedValue.ToString());
            int productoid = int.Parse(cbProducto.SelectedValue.ToString());
            int cantidad = int.Parse(tbCantidad.Text);
            Producto producto = nproducto.BuscarPorId(productoid);
            float precio = (float)(producto.Precio * cantidad);

            Venta ventas = new Venta()
            {
                ClienteId = clienteid,
                EmpleadoId = empleadoid,
                ProductoId = productoid,
                Cantidad = int.Parse(tbCantidad.Text),
                FechaVenta = dtpFechaVenta.Value.Date,
                TipoEntrega = cbTipoEntrega.Text,
                MontoTotal = precio
            };
            String mensaje = nventa.Registrar(ventas);
            MessageBox.Show(mensaje);


            MostrarVenta(nventa.ListarTodo());
        }


        private void button2btnVerDetalleVenta_Click(object sender, EventArgs e)
        {
            FormDetalleVenta form = new FormDetalleVenta();
            form.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

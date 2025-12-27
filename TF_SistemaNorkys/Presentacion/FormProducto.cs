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
    public partial class FormProducto : Form
    {
        private NProducto nProducto = new NProducto();
        private NEmpleado nEmpleado = new NEmpleado();
        public FormProducto()
        {
            InitializeComponent();
            MostrarProductos(nProducto.ListarTodo());
            CargarEmpleados(nEmpleado.ListarTodo());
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
            dgProductos.Rows.Clear();
            foreach (var p in productos)
            {
                dgProductos.Rows.Add(
                    p.ProductoId,
                    p.Nombre,
                    p.Categoria,
                    p.FechaVencimiento.ToShortDateString(),
                    p.Precio.ToString("F2"),
                    p.FechaRegistro.ToShortDateString(),
                    p.Empleado.Nombre + " " + p.Empleado.Apellido,
                    p.FechaModificacion.ToShortDateString(),
                    p.Estado ? "Sí" : "No"
                );
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "" || tbCategoria.Text == "" || tbPrecio.Text == "" || cbUsuarioRegistro.SelectedIndex < 0)
            {
                MessageBox.Show("Ingrese todos los campos.");
                return;
            }

            Producto producto = new Producto()
            {
                Nombre = tbNombre.Text,
                Categoria = tbCategoria.Text,
                FechaVencimiento = dtpFechaVencimiento.Value,
                Precio = float.Parse(tbPrecio.Text),
                EmpleadoId = ((Empleado)cbUsuarioRegistro.SelectedItem).EmpleadoId
            };

            String mensaje = nProducto.Registrar(producto);
            MessageBox.Show(mensaje);
            MostrarProductos(nProducto.ListarTodo());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un registro.");
                return;
            }

            int productoId = int.Parse(dgProductos.SelectedRows[0].Cells[0].Value.ToString());
            String mensaje = nProducto.Eliminar(productoId);
            MostrarProductos(nProducto.ListarTodo());
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un registro.");
                return;
            }
            int productoId = int.Parse(dgProductos.SelectedRows[0].Cells[0].Value.ToString());
            Producto producto = nProducto.BuscarPorId(productoId);
            if (producto == null)
            {
                MessageBox.Show("El producto no existe");
                return;
            }
            FormModificarProducto form = new FormModificarProducto(producto);
            form.ShowDialog();
            MostrarProductos(nProducto.ListarTodo());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

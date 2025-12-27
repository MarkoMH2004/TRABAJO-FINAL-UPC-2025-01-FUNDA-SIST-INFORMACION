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
    public partial class FormCliente : Form
    {
        private NCliente nCliente = new NCliente();

        public FormCliente()
        {
            InitializeComponent();
            MostrarClientes(nCliente.ListarTodo());
        }

        private void MostrarClientes(List<Cliente> clientes)
        {
            dgClientes.DataSource = null;
            if (clientes.Count == 0)
            {
                return;
            }
            else
            {
                dgClientes.DataSource = clientes;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "" || tbApellidos.Text == "" || tbTelefono.Text == "" || tbDireccion.Text == "" || dtpFechaRegistro.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos.");
                return;
            }

            Cliente cliente = new Cliente()
            {
                Nombre = tbNombre.Text,
                Apellido = tbApellidos.Text,
                Telefono = tbTelefono.Text,
                Direccion = tbDireccion.Text,
                FechaRegistro = DateTime.Now
            };

            String mensaje = nCliente.Registrar(cliente);
            MessageBox.Show(mensaje);
            MostrarClientes(nCliente.ListarTodo());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un registro.");
                return;
            }

            int clienteId = int.Parse(dgClientes.SelectedRows[0].Cells[0].Value.ToString());
            String mensaje = nCliente.Eliminar(clienteId);
            MostrarClientes(nCliente.ListarTodo());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

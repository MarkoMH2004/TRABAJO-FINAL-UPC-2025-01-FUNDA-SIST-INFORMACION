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
    public partial class FormEmpleado : Form
    {
        private NEmpleado nEmpleado = new NEmpleado();

        public FormEmpleado()
        {
            InitializeComponent();
            MostrarEmpleados(nEmpleado.ListarTodo());
        }

        private void MostrarEmpleados(List<Empleado> empleados)
        {
            dgEmpleados.DataSource = null;
            if (empleados.Count == 0)
            {
                return;
            }
            else
            {
                dgEmpleados.DataSource = empleados;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "" || tbApellidos.Text == "" || tbRol.Text == "" || tbTelefono.Text == "" || tbCorreo.Text == "" || dtpFechaContrato.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos.");
                return;
            }
            Empleado empleado = new Empleado()
            {
                Nombre = tbNombre.Text,
                Apellido = tbApellidos.Text,
                Rol = tbRol.Text,
                Telefono = tbTelefono.Text,
                Correo = tbCorreo.Text,
                FechaContrato = dtpFechaContrato.Value.Date,
                Estado = true
            };

            String mensaje = nEmpleado.Registrar(empleado);
            MessageBox.Show(mensaje);
            MostrarEmpleados(nEmpleado.ListarTodo());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgEmpleados.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un registro.");
                return;
            }

            int empleadoId = int.Parse(dgEmpleados.SelectedRows[0].Cells[0].Value.ToString());
            String mensaje = nEmpleado.Eliminar(empleadoId);
            MostrarEmpleados(nEmpleado.ListarTodo());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

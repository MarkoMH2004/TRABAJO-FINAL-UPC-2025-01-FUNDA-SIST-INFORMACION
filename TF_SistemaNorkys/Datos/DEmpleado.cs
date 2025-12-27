using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DEmpleado
    {
        public String Registrar(Empleado empleado)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    context.Empleado.Add(empleado);
                    context.SaveChanges();
                }
                return "Se ha registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int empleadoId)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    Empleado empleadoTemp = context.Empleado.Find(empleadoId);
                    context.Empleado.Remove(empleadoTemp);
                    context.SaveChanges();
                }
                return "Se ha registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Empleado> ListarTodo()
        {
            List<Empleado> empleados = new List<Empleado>();
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    empleados = context.Empleado.ToList();
                }
                return empleados;
            }
            catch (Exception ex)
            {
                return empleados;
            }
        }
    }
}

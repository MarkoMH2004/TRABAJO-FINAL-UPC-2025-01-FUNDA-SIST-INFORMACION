using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DVenta
    {
        public string Registrar(Venta venta)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    context.Venta.Add(venta);
                    context.SaveChanges();
                }
                return "Se ha registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        public String Eliminar(int ventaId)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    Venta ventaTemp = context.Venta.Find(ventaId);
                    context.Venta.Remove(ventaTemp);
                    context.SaveChanges();
                }
                return "Se ha eliminado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Venta> ListarTodoVenta()
        {
            List<Venta> ventas = new List<Venta>();
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    ventas = context.Venta.ToList();
                }
                return ventas;
            }
            catch (Exception ex)
            {
                return ventas;
            }
        }

        public List<Venta> BuscarPorCliente(int clienteId)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    return context.Venta
                        .Include("Cliente")
                        .Include("Empleado")
                        .Include("Producto")
                        .Where(v => v.ClienteId == clienteId)
                        .ToList();
                }
            }
            catch (Exception)
            {
                return new List<Venta>();
            }
        }



        public List<Venta> ListarPorTipoEntrega(string tipoEntrega)
        {
            List<Venta> ventas = new List<Venta>();
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    ventas = context.Venta
                        .Include("Cliente")
                        .Include("Empleado")
                        .Include("Producto")
                        .Where(v => v.TipoEntrega == tipoEntrega)
                        .ToList();
                }
                return ventas;
            }
            catch (Exception)
            {
                return ventas;
            }
        }

        public int ObtenerUltimoId()
        {
            using (var context = new BD_NorkysEntities())
            {
                return context.Venta.OrderByDescending(v => v.VentaId).Select(v => v.VentaId).FirstOrDefault();
            }
        }



    }
}

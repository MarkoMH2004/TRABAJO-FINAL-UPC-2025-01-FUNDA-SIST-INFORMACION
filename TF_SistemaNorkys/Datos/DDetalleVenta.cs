using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DDetalleVenta
    {
       
        public List<object> ListarDetalleVentas()
        {
            using (var context = new BD_NorkysEntities())
            {
                var detalles = context.Venta
                    .Include("Cliente")
                    .Include("Producto")
                    .Include("Empleado")
                    .Select(v => new
                    {
                        v.VentaId,
                        Cliente = v.Cliente.Nombre + " " + v.Cliente.Apellido,
                        Producto = v.Producto.Nombre,
                        Empleado = v.Empleado.Nombre + " " + v.Empleado.Apellido,
                        v.Cantidad,
                        v.MontoTotal,
                        Fecha = v.FechaVenta,
                        v.TipoEntrega
                    }).ToList<object>();

                return detalles;
            }
        }


    }
}

using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NProducto
    {
        private DProducto dProducto = new DProducto();
        public String Registrar(Producto producto)
        {
            producto.FechaRegistro = DateTime.Now;
            producto.Estado = false;
            return dProducto.Registrar(producto);
        }

        public String Eliminar(int productoId)
        {
            return dProducto.Eliminar(productoId);
        }

        public List<Producto> ListarTodo()
        {
            return dProducto.ListarTodo();
        }

        public String Editar(Producto producto)
        {
            producto.FechaModificacion = DateTime.Now;
            return dProducto.Editar(producto);
        }

        public Producto BuscarPorId(int id)
        {
            return dProducto.BuscarPorId(id);
        }

        // reportes
        public List<Producto> ListarOrdenadoPorPrecio()
        {
            return dProducto.ListarTodo().OrderBy(p => p.Precio).ToList();
        }
    }
}

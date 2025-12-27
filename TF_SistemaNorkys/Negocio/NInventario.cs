using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NInventario
    {
        private DInventario dinventario = new DInventario();

        public String Registrar(Inventario inventario)
        {
            inventario.FechaRegistro = DateTime.Now;
            inventario.Estado = false;
            return dinventario.Registrar(inventario);
        }
        public List<Inventario> ListarTodo()
        {
            return dinventario.ListarTodoInventario();
        }
        public String Editar(Inventario inventario)
        {
            inventario.FechaModificacion = DateTime.Now;
            return dinventario.Editar(inventario);
        }

        public Inventario BuscarPorId(int id)
        {
            return dinventario.BuscarPorId(id);
        }

        public List<Inventario> ListarPorProveedor(string proveedor)
        {
            return dinventario.ListarPorProveedor(proveedor);
        }

    }
}

using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NVenta
    {
        private DVenta dventa = new DVenta();

        public String Registrar(Venta venta)
        {
            return dventa.Registrar(venta);
        }
        public String Eliminar(int venta)
        {
            return dventa.Eliminar(venta);
        }
        public List<Venta> ListarTodo()
        {
            return dventa.ListarTodoVenta();
        }

        public List<Venta> BuscarPorCliente(int clienteId)
        {
            return dventa.BuscarPorCliente(clienteId);
        }

        public List<Venta> ListarPorTipoEntrega(string tipoEntrega)
        {
            return dventa.ListarPorTipoEntrega(tipoEntrega);
        }

        public int ObtenerUltimoId()
        {
            return dventa.ObtenerUltimoId();
        }



    }
}

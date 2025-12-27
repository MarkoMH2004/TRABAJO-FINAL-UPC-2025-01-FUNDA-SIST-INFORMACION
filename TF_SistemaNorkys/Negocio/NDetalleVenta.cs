using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{

    public class NDetalleVenta
    {
        private DDetalleVenta ddetalleventa = new DDetalleVenta();

        public List<object> ListarDetalleVentas()
        {
            return ddetalleventa.ListarDetalleVentas();
        }

    }
}

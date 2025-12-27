using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DInventario
    {
        public String Registrar(Inventario inventario)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    context.Inventario.Add(inventario);
                    context.SaveChanges();
                }
                return "Se ha registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Inventario> ListarTodoInventario()
        {
            List<Inventario> inventarios = new List<Inventario>();
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    inventarios = context.Inventario.ToList();
                }
                return inventarios;
            }
            catch (Exception ex)
            {
                return inventarios;
            }
        }

        public string Editar(Inventario inventario)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    var inventarioExistente = context.Inventario.Find(inventario.InventarioId);
                    if (inventarioExistente == null)
                        return "Producto no encontrado.";

                    inventarioExistente.ProductoId = inventario.ProductoId;
                    inventarioExistente.Stock = inventario.Stock;
                    inventarioExistente.PrecioCompra = inventario.PrecioCompra;
                    inventarioExistente.PrecioVenta = inventario.PrecioVenta;
                    inventarioExistente.Lote = inventario.Lote;
                    inventarioExistente.Proveedor = inventario.Proveedor;
                    inventarioExistente.UbicacionAlmacen = inventario.UbicacionAlmacen;
                    inventarioExistente.EmpleadoId = inventario.EmpleadoId;
                    inventarioExistente.Estado = inventario.Estado;

                    context.SaveChanges();
                    return "Se ha actualizado correctamente.";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public Inventario BuscarPorId(int id)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    return context.Inventario
                        .Include("Empleado")
                        .FirstOrDefault(i => i.InventarioId == id);
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        public List<Inventario> ListarPorProveedor(string proveedor)
        {
            List<Inventario> inventarios = new List<Inventario>();
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    inventarios = context.Inventario
                        .Include("Producto")
                        .Include("Empleado")
                        .Where(i => i.Proveedor.Contains(proveedor))
                        .ToList();
                }
                return inventarios;
            }
            catch (Exception ex)
            {
                return inventarios;
            }
        }



    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DProducto
    {
        public String Registrar(Producto producto)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    context.Producto.Add(producto);
                    context.SaveChanges();
                }
                return "Se ha registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int productoId)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    Producto productoTemp = context.Producto.Find(productoId);
                    context.Producto.Remove(productoTemp);
                    context.SaveChanges();
                }
                return "Se ha registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Producto> ListarTodo()
        {
            List<Producto> productos = new List<Producto>();
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    productos = context.Producto.Include("Empleado").ToList();
                }
                return productos;
            }
            catch (Exception ex)
            {
                return productos;
            }
        }

        public string Editar(Producto producto)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    var productoExistente = context.Producto.Find(producto.ProductoId);
                    if (productoExistente == null)
                        return "Producto no encontrado.";

                    productoExistente.Nombre = producto.Nombre;
                    productoExistente.Categoria = producto.Categoria;
                    productoExistente.FechaVencimiento = producto.FechaVencimiento;
                    productoExistente.Precio = producto.Precio;
                    productoExistente.EmpleadoId = producto.EmpleadoId;
                    productoExistente.FechaModificacion = producto.FechaModificacion;
                    productoExistente.Estado = producto.Estado;

                    context.SaveChanges();
                    return "Se ha actualizado correctamente.";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public Producto BuscarPorId(int id)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    return context.Producto.Include("Empleado").FirstOrDefault(p => p.ProductoId == id);
                }
            }
            catch (Exception)
            {
                return null;
            }
        }


    }
}

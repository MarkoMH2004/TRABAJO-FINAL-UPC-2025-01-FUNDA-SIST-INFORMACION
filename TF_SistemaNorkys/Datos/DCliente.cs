using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DCliente
    {
        public String Registrar(Cliente cliente)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    context.Cliente.Add(cliente);
                    context.SaveChanges();
                }
                return "Se ha registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int clienteId)
        {
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    Cliente clienteTemp = context.Cliente.Find(clienteId);
                    context.Cliente.Remove(clienteTemp);
                    context.SaveChanges();
                }
                return "Se ha registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Cliente> ListarTodo()
        {
            List<Cliente> clientes = new List<Cliente>();
            try
            {
                using (var context = new BD_NorkysEntities())
                {
                    clientes = context.Cliente.ToList();
                }
                return clientes;
            }
            catch (Exception ex)
            {
                return clientes;
            }
        }
    }
}

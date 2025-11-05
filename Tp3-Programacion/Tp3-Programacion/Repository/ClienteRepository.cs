using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tp3_Programacion.Data;
using Tp3_Programacion.Models;

namespace Tp3_Programacion.Repository
{
    public static class ClienteRepository
    {
        public static Cliente ConsultarCliente(string dni)
        {
            using var context = new AplicationDbContextcs();

            var cliente = context.Clientes
                .FirstOrDefault(c => c.DNI.ToString() == dni);

            return cliente;
        }

        public static void GuardarCliente(Cliente cliente)
        {
            using var context = new AplicationDbContextcs();
            context.Clientes.Add(cliente);
            context.SaveChanges();
        }
    }
}

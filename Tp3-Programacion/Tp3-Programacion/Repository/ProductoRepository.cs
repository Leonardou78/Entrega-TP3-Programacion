using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using Tp3_Programacion.Data;
using Tp3_Programacion.Models;

namespace Tp3_Programacion.Repository
{
    public static class ProductoRepository
    {
        public static Producto ConsultarProducto(string nombre)
        {
            using var context = new AplicationDbContextcs();

            var producto = context.Productos
                .FirstOrDefault(p => p.Nombre == nombre);

            return producto;
        }

        public static void GuardarProducto(Producto producto)
        {
            using var context = new AplicationDbContextcs();
            context.Productos.Add(producto);
            context.SaveChanges();
        }
        public static void ActualizarProducto(Producto producto)
        {
            using var context = new AplicationDbContextcs();
            context.Productos.Update(producto);
            context.SaveChanges();
        }
    }
}

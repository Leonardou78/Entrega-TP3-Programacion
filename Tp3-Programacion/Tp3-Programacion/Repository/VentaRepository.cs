using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tp3_Programacion.Data;
using Tp3_Programacion.Models;

namespace Tp3_Programacion.Repository
{
    public static class VentaRepository
    {
        public static void GuardarVenta(Venta venta)
        {
            using var context = new Data.AplicationDbContextcs();
            context.Ventas.Add(venta);
            context.SaveChanges();
        }
        public static void ActualizarTotal(Venta venta)
        {
            using var context = new AplicationDbContextcs();
            context.Ventas.Update(venta);
            context.SaveChanges();
        }
        public static void MostrarGananciaPorCliente()
        {
            using var context = new AplicationDbContextcs();

            var ganancia = context.Ventas
                .ToList()
                .GroupBy(v => v.ClienteId)
                .Select(g => new
                {
                    ClienteId = g.Key,
                    TotalGastado = g.Sum(v => v.Total)

                }).ToList();

            Console.WriteLine("Ganancia por cliente:");
            foreach (var item in ganancia)
            {
                Console.WriteLine($"UsuarioID: {item.ClienteId} - Ganancia Total: {item.TotalGastado}");
            }
        }

        public static void MostrarCantidadVentasPorCliente()
        {
            using var context = new AplicationDbContextcs();
            var cantidadVentas = context.Ventas
                .ToList()
                .GroupBy(v => v.ClienteId)
                .Select(g => new
                {
                    ClienteId = g.Key,
                    CantidadVentas = g.Count()
                }).ToList();
            Console.WriteLine("Cantidad de ventas por cliente:");
            foreach (var item in cantidadVentas)
            {
                Console.WriteLine($"UsuarioID: {item.ClienteId} - Cantidad de Ventas: {item.CantidadVentas}");
            }
        }
    }
}

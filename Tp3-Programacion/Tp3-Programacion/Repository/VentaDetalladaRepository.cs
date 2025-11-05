using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tp3_Programacion.Data;
using Tp3_Programacion.Models;

namespace Tp3_Programacion.Repository
{
    public static class VentaDetalladaRepository
    {
        public static void GuardarVentaDetallada(VentaDetalla ventaDetalla)
        {
            using var context = new AplicationDbContextcs();
            context.VentaDetalles.Add(ventaDetalla);
            context.SaveChanges();
        }
        public static VentaDetalla ConsultarProductoEnVenta(int ventaId, int productoId)
        {
            using var context = new AplicationDbContextcs();
            var ventadetallada =context.VentaDetalles
                .FirstOrDefault(vd => vd.VentaId == ventaId && vd.ProductoId == productoId);
            return ventadetallada;
        }

        public static void ActualizarVentaDetallada(VentaDetalla ventaDetalla)
        {
            using var context = new AplicationDbContextcs();
            context.VentaDetalles.Update(ventaDetalla);
            context.SaveChanges();
        }

    }
}

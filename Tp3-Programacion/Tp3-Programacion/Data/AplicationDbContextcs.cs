using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tp3_Programacion.Models;

namespace Tp3_Programacion.Data
{
    public class AplicationDbContextcs : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<VentaDetalla> VentaDetalles { get; set; }  
        public DbSet<Producto> Productos { get; set; }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=TP3-Programacion;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}

using GimnasioSolucionAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GimnasioSolucionAPI.Data
{
    public class GimnasioContext : DbContext
    {
        public GimnasioContext(DbContextOptions<GimnasioContext> options) : base(options) { }

        public DbSet<Pago> Pagos { get; set; } // Configuración de DbSet


    }
}

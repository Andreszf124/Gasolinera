using System.Data.Entity;
using Gasolinera.Models.Entidades;

namespace Gasolinera.Infrastructure.DbContexts
{
    public class GasolineraContext : DbContext
    {
        public GasolineraContext()
            : base("name=GasolineraConexion")
        {
        }

        public DbSet<Producto> Productos { get; set; }
    }
}
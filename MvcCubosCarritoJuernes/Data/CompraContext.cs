using Microsoft.EntityFrameworkCore;
using MvcCubosCarritoJuernes.Models;

namespace MvcCubosCarritoJuernes.Data
{
    public class CompraContext : DbContext
    {
        public CompraContext(DbContextOptions<CompraContext> options) : base(options) { }

        public DbSet<Cubo> Cubos { get; set; }

        public DbSet<Compra> Compras { get; set; }
    }
}

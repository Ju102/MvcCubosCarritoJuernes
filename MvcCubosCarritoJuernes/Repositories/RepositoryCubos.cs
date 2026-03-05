using Microsoft.EntityFrameworkCore;
using MvcCubosCarritoJuernes.Data;
using MvcCubosCarritoJuernes.Models;
using System.Threading.Tasks;

namespace MvcCubosCarritoJuernes.Repositories
{
    public class RepositoryCubos
    {
        private readonly CompraContext context;

        public RepositoryCubos(CompraContext context)
        {
            this.context = context;
        }

        public async Task<List<Cubo>> GetListaCubosAsync()
        {
            var consulta = from datos in this.context.Cubos select datos;
            List<Cubo> cubos = await consulta.ToListAsync();

            return cubos;
        }

        public async Task<Cubo> FindCuboByIdAsync(int idCubo)
        {
            var consulta = from datos in this.context.Cubos where datos.IdCubo == idCubo select datos;
        
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task<List<Cubo>> GetListaCubosInSessionAsync(List<int> carrito)
        {
            var consulta = from datos in this.context.Cubos where carrito.Contains(datos.IdCubo) select datos;
            return await consulta.ToListAsync();
        }

        public async Task InsertCuboAsync(string nombre, string modelo, string marca, string imagen, int precio)
        {
            int idCubo = await this.context.Cubos.MaxAsync(c => c.IdCubo) + 1; 

            Cubo cubo = new Cubo()
            {
                IdCubo = idCubo,
                Nombre = nombre,
                Modelo = modelo,
                Marca = marca,
                Imagen = imagen,
                Precio = precio
            };
            await this.context.Cubos.AddAsync(cubo);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateCuboAsync(int idCubo, string nombre, string modelo, string marca, string imagen, int precio)
        {
            Cubo cubo = await this.context.Cubos.FindAsync(idCubo);

            if (cubo != null)
            {
                cubo.Nombre = nombre;
                cubo.Modelo = modelo;
                cubo.Marca = marca;
                cubo.Imagen = imagen;
                cubo.Precio = precio;

                await this.context.SaveChangesAsync();
            }
        }

        public async Task InsertCompraAsync(int idCubo, int cantidad, int precio)
        {
            int idCompra = await this.context.Compras.MaxAsync(c => c.IdCompra) + 1;

            Compra compra = new Compra()
            {
                IdCompra = idCompra,
                IdCubo = idCubo,
                Cantidad = cantidad,
                Precio = precio,
                FechaPedido = DateTime.Now
            };

            await this.context.Compras.AddAsync(compra);
            await this.context.SaveChangesAsync();
        }
    }
}

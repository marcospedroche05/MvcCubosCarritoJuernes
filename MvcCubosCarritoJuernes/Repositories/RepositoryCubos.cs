using Microsoft.EntityFrameworkCore;
using MvcCubosCarritoJuernes.Data;
using MvcCubosCarritoJuernes.Models;

namespace MvcCubosCarritoJuernes.Repositories
{
    public class RepositoryCubos
    {
        HospitalContext context;
        public RepositoryCubos(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            var consulta = from datos in this.context.Cubos
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<List<Cubo>> GetCubosSessionAsync(List<int> idsCubos)
        {
            var consulta = from datos in this.context.Cubos
                           where idsCubos.Contains(datos.IdCubo)
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Cubo> FindCuboAsync(int idcubo)
        {
            var consulta = from datos in this.context.Cubos
                           where datos.IdCubo == idcubo
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task InsertCuboAsync(int idcubo, string nombre, string modelo, string marca, string imagen, int precio)
        {
            Cubo cubo = new Cubo
            {
                IdCubo = idcubo,
                Nombre = nombre,
                Modelo = modelo,
                Marca = marca,
                Imagen = imagen,
                Precio = precio
            };
            await this.context.Cubos.AddAsync(cubo);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateCuboAsync(int idcubo, string nombre, string modelo, string marca, string imagen, int precio)
        {
            Cubo cubo = await FindCuboAsync(idcubo);
            cubo.Nombre = nombre;
            cubo.Modelo = modelo;
            cubo.Marca = marca;
            cubo.Imagen = imagen;
            cubo.Precio = precio;
            await this.context.SaveChangesAsync();
        }

        public async Task<List<Compra>> GetComprasAsync()
        {
            var consulta = from datos in this.context.Compras
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task RealizarCompra(int idCubo, int cantidad, int precio)
        {
            List<Compra> compras = await GetComprasAsync();
            int idCompra = compras.Max(x => x.IdCompra) + 1;
            Compra compra = new Compra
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

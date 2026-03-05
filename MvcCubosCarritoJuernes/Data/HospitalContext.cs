using Microsoft.EntityFrameworkCore;
using MvcCubosCarritoJuernes.Models;

namespace MvcCubosCarritoJuernes.Data
{
    public class HospitalContext: DbContext
    {
        public HospitalContext(DbContextOptions<HospitalContext> options): base(options) { }

        public DbSet<Cubo> Cubos { get; set; }
        public DbSet<Compra> Compras { get; set; }
    }
}

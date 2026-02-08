using FrotaVeicular.Models;
using Microsoft.EntityFrameworkCore;

namespace FrotaVeicular.Data
{
    public class ConexaoBD : DbContext
    {
        public ConexaoBD(DbContextOptions<ConexaoBD> options) : base(options) { }

        public DbSet<MotoristaModel> Motoristas { get; set; } = null;
        public DbSet<Veiculo> Veiculos { get; set; } = null;
        public DbSet<MovimentacaoDeFrota> MovimentacoesDeFrota { get; set; } = null;
    }
}

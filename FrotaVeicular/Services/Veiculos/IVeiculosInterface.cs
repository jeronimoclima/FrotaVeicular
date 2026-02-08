using FrotaVeicular.Dtos;
using FrotaVeicular.Models;

namespace FrotaVeicular.Services.Veiculos
{
    public interface IVeiculosInterface
    {
       Task<Resposta<List<Veiculo>>> BuscarTodosOsVeiculos();
       Task<Resposta<Veiculo>> BuscarVeiculoPorCodigo(CodigoVeicularDto codigoDoVeiculo);
       Task<Resposta<Veiculo>> AdicionarVeiculo(AdcionarVeiculoDto Veiculo);
       Task<Resposta<Veiculo>> AtualizarVeiculo(Veiculo veiculoAtualizado);
       Task<Resposta<Veiculo>> DeletarVeiculo(int id);

    }
}

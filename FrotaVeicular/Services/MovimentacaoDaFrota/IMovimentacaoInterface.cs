using FrotaVeicular.Dtos;
using FrotaVeicular.Models;

namespace FrotaVeicular.Services.MovimentacaoDaFrota
{
    public interface IMovimentacaoInterface
    {
        Task<Resposta<List<MovimentacaoDeFrota>>> BuscarTodoasAsMivimentacoesDasFrotas();
        Task<Resposta<MovimentacaoDeFrota>> BuscarMivimentacaoPorId(int id);
        Task<Resposta<List<MovimentacaoDeFrota>>> BuscarMovimentacaoPorCodigoVeicular(CodigoVeicularDto codigoVeicularDto);
        Task<Resposta<MovimentacaoDeFrota>> CadastrarNovaMovimentacaoDeFrota(RegistroDeMovimentacoesDtos novaMovimentacao); 
        Task<Resposta<MovimentacaoDeFrota>> AtualizarMovimentacaoDeFrota(int idMovimentacao,AtualizarDtos movimentacaoAtualizada);   
        Task<Resposta<MovimentacaoDeFrota>> DeletarMovimentacaoDeFrota(int id);
        Task<Resposta<MovimentacaoDeFrota>> EncerrarMovimentacao(int id, EncerrarMovimentacaoDto Dto);

    }
}

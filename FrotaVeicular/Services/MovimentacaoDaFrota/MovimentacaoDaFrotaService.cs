using FrotaVeicular.Data;
using FrotaVeicular.Dtos;
using FrotaVeicular.Models;
using Microsoft.EntityFrameworkCore;

namespace FrotaVeicular.Services.MovimentacaoDaFrota
{
    public class MovimentacaoDaFrotaService : IMovimentacaoInterface
    {
        private readonly ConexaoBD _context;

        public MovimentacaoDaFrotaService(ConexaoBD context )
        {
            _context = context;
        }
        //public async Task<Resposta<MovimentacaoDeFrota>> CadastrarNovaMovimentacaoDeFrota(RegistroDeMovimentacoesDtos novaMovimentacao)
        //{
        //    var resposta = new Resposta<MovimentacaoDeFrota>();
        //    try
        //    {
        //        var veiculo = await _context.Veiculos.FirstOrDefaultAsync(v => v.CodigoDoVeiculo == novaMovimentacao.CodigoDoVeiculo);
        //        if (veiculo == null)
        //        {
        //            resposta.Sucesso = false;
        //            resposta.Mensagem = "Veículo não encontrado.";
        //            return resposta;
        //        }
        //        if (veiculo.EmRota)
        //        {
        //            resposta.Sucesso = false;
        //            resposta.Mensagem = "Veículo já em rota.";
        //            return resposta;
        //        }

        //        var motorista = await _context.Motoristas.FirstOrDefaultAsync(m => m.Id == novaMovimentacao.MotoristaId);

        //        if (!motorista.Ativo)
        //        {
        //            resposta.Sucesso = false;
        //            resposta.Mensagem = "Motorista inativo.";
        //            return resposta;
        //        }

        //        if (motorista.ValidadeDaCNH < DateTime.Today)
        //        {
        //            resposta.Sucesso = false;
        //            resposta.Mensagem = "CNH vencida.";
        //            return resposta;
        //        }

        //        var movimentacao = new MovimentacaoDeFrota
        //        {
        //            DataHoraSaida = novaMovimentacao.DataHoraSaida,
        //            KmSaida = novaMovimentacao.KmSaida,
        //            Destino = novaMovimentacao.Destino,
        //            Origem = novaMovimentacao.Origem,
        //            Observacao = novaMovimentacao.Observacao,
        //            Veiculo = veiculo,
        //            Motorista = motorista!
        //        };

        //        veiculo.EmRota = true;
        //        _context.MovimentacoesDeFrota.Add(movimentacao);
        //        await _context.SaveChangesAsync();
        //        resposta.Sucesso = true;
        //        resposta.Mensagem = "Movimentação cadastrada com sucesso.";
        //        resposta.Dados = movimentacao;
        //    }
        //    catch (Exception)
        //    {
        //        resposta.Sucesso = false;
        //        resposta.Mensagem = "Erro ao cadastrar movimentação.";
        //        return resposta;
        //    }

        //    return resposta;
        //}
        public async Task<Resposta<MovimentacaoDeFrota>> CadastrarNovaMovimentacaoDeFrota(RegistroDeMovimentacoesDtos novaMovimentacao)
        {
            var resposta = new Resposta<MovimentacaoDeFrota>();

            try
            {
                // 1️⃣ Buscar veículo
                var veiculo = await _context.Veiculos
                    .FirstOrDefaultAsync(v => v.CodigoDoVeiculo == novaMovimentacao.CodigoDoVeiculo);

                if (veiculo == null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Veículo não encontrado.";
                    return resposta;
                }

                if (veiculo.EmRota)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Veículo já está em rota.";
                    return resposta;
                }

                // 2️⃣ Buscar motorista
                var motorista = await _context.Motoristas
                    .FirstOrDefaultAsync(m => m.Id == novaMovimentacao.MotoristaId);

                if (motorista == null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Motorista não encontrado.";
                    return resposta;
                }

                if (!motorista.Ativo)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Motorista inativo.";
                    return resposta;
                }

                if (motorista.ValidadeDaCNH < DateTime.Today)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "CNH vencida.";
                    return resposta;
                }

                // 3️⃣ Criar movimentação
                var movimentacao = new MovimentacaoDeFrota
                {
                    DataHoraSaida = novaMovimentacao.DataHoraSaida,
                    KmSaida = novaMovimentacao.KmSaida,
                    Origem = novaMovimentacao.Origem,
                    Destino = novaMovimentacao.Destino,
                    Observacao = novaMovimentacao.Observacao,
                    Veiculo = veiculo,
                    Motorista = motorista
                };

                // 4️⃣ Marcar veículo como em rota
                veiculo.EmRota = true;

                _context.MovimentacoesDeFrota.Add(movimentacao);
                await _context.SaveChangesAsync();

                resposta.Sucesso = true;
                resposta.Mensagem = "Movimentação cadastrada com sucesso.";
                resposta.Dados = movimentacao;
                return resposta;
            }
            catch (Exception)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro ao cadastrar movimentação.";
                return resposta;
            }
        }

        //public async Task<Resposta<MovimentacaoDeFrota>> AtualizarMovimentacaoDeFrota(int idMovimentacao, AtualizarDtos movimentacaoAtualizada)
        //{
        //    var resposta = new Resposta<MovimentacaoDeFrota>();
        //    try
        //    {


        //        var veiculo = await _context.Veiculos.FirstOrDefaultAsync(v => v.CodigoDoVeiculo == movimentacaoAtualizada.CodigoDoVeiculo);
        //        if (veiculo.EmRota == false )
        //        {
        //            resposta.Mensagem = "Rota nao encontrada";
        //            return resposta;
        //        }

        //     veiculo.EmRota = false;
        //        var movimentacao = await _context.MovimentacoesDeFrota
        //            .Include(v => v.Veiculo)
        //            .Include(x=> x.Motorista)
        //            .FirstOrDefaultAsync(m => m.Id==idMovimentacao);   

        //        movimentacao.DataHoraRetorno = movimentacaoAtualizada.DataHoraRetorno;
        //        movimentacao.KmRetorno = movimentacaoAtualizada.KmRetorno;

        //        if (movimentacao.KmRetorno < movimentacao.KmSaida)
        //        {
        //            resposta.Mensagem = "Km de retorno nao pode ser menor que o da saida!";
        //            return resposta;
        //        }

        //        veiculo.KmAtual = movimentacaoAtualizada.KmRetorno.Value;


        //        _context.MovimentacoesDeFrota.Update(movimentacao);
        //        _context.Veiculos.Update(veiculo);
        //        await _context.SaveChangesAsync();
        //        resposta.Sucesso = true;
        //        resposta.Mensagem = "Movimentação atualizada com sucesso.";
        //        resposta.Dados = movimentacao;
        //        return resposta;


        //    }
        //    catch (Exception)
        //    {
        //        resposta.Sucesso = false;
        //        resposta.Mensagem = "Erro ao atualizar movimentação.";
        //        return resposta;
        //    }
        //}
        public async Task<Resposta<MovimentacaoDeFrota>> AtualizarMovimentacaoDeFrota(
    int idMovimentacao,
    AtualizarDtos movimentacaoAtualizada)
        {
            var resposta = new Resposta<MovimentacaoDeFrota>();

            try
            {
                // 1️⃣ Buscar movimentação com veículo e motorista
                var movimentacao = await _context.MovimentacoesDeFrota
                    .Include(m => m.Veiculo)
                    .Include(m => m.Motorista)
                    .FirstOrDefaultAsync(m => m.Id == idMovimentacao);

                if (movimentacao == null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Movimentação não encontrada.";
                    return resposta;
                }

                if (!movimentacao.Veiculo.EmRota)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Veículo não está em rota.";
                    return resposta;
                }

                // 2️⃣ Atualizar dados
                movimentacao.DataHoraRetorno = movimentacaoAtualizada.DataHoraRetorno;
                movimentacao.KmRetorno = movimentacaoAtualizada.KmRetorno;

                if (movimentacao.KmRetorno < movimentacao.KmSaida)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "KM de retorno não pode ser menor que o de saída.";
                    return resposta;
                }

                // 3️⃣ Atualizar veículo
                movimentacao.Veiculo.KmAtual = movimentacaoAtualizada.KmRetorno.Value;
                movimentacao.Veiculo.EmRota = false;

                await _context.SaveChangesAsync();

                resposta.Sucesso = true;
                resposta.Mensagem = "Movimentação atualizada com sucesso.";
                resposta.Dados = movimentacao;
                return resposta;
            }
            catch (Exception)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro ao atualizar movimentação.";
                return resposta;
            }
        }

        public async Task<Resposta<List<MovimentacaoDeFrota>>> BuscarMovimentacaoPorCodigoVeicular(CodigoVeicularDto codigoVeicularDto)
        {
            var resposta = new Resposta<List<MovimentacaoDeFrota>>();
            try
            {
                var movimentacoes = await _context.MovimentacoesDeFrota
                    .Include(m => m.Veiculo)
                    .Include(m => m.Motorista)
                    .Where(m => m.Veiculo.CodigoDoVeiculo == codigoVeicularDto.CodigoDoVeiculo)
                    .ToListAsync();

                resposta.Sucesso = true;
                resposta.Dados = movimentacoes;
                return resposta;
            }
            catch (Exception)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro ao Listar movimentação.";
                return resposta;
            }
        }

        public async Task<Resposta<List<MovimentacaoDeFrota>>> BuscarTodoasAsMivimentacoesDasFrotas()
        {
            var resposta = new Resposta<List<MovimentacaoDeFrota>>();
            try
            {
                var movimentacoes = await _context.MovimentacoesDeFrota
                    .Include(m => m.Veiculo)
                    .Include(m => m.Motorista)
                    .ToListAsync();
                resposta.Sucesso = true;
                resposta.Dados = movimentacoes;
                return resposta;

            }
            catch (Exception)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro ao cadastrar movimentação.";
                return resposta;
            }
        }



        //public async Task<Resposta<MovimentacaoDeFrota>> DeletarMovimentacaoDeFrota(int id)
        //{
        //    var resposta = new Resposta<MovimentacaoDeFrota>();
        //    try
        //    {
        //        var movimentacao = await _context.MovimentacoesDeFrota.FirstOrDefaultAsync(x=> x.Id == id);
        //        if (movimentacao == null)
        //        {
        //            resposta.Sucesso = false;
        //            resposta.Mensagem = "Movimentação não encontrada.";
        //            return resposta;
        //        }
        //        _context.MovimentacoesDeFrota.Remove(movimentacao);
        //        await _context.SaveChangesAsync();
        //        resposta.Sucesso = true;
        //        resposta.Mensagem = "Movimentação deletada com sucesso.";
        //        return resposta;

        //    }
        //    catch (Exception)
        //    {
        //        resposta.Sucesso = false;
        //        resposta.Mensagem = "Erro ao deletar movimentação.";
        //        return resposta;
        //    }
        //}
        public async Task<Resposta<MovimentacaoDeFrota>> DeletarMovimentacaoDeFrota(int id)
        {
            var resposta = new Resposta<MovimentacaoDeFrota>();

            try
            {
                var movimentacao = await _context.MovimentacoesDeFrota
                    .Include(m => m.Veiculo)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (movimentacao == null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Movimentação não encontrada.";
                    return resposta;
                }

                // 1️⃣ Liberar veículo
                movimentacao.Veiculo.EmRota = false;

                // 2️⃣ Remover movimentação
                _context.MovimentacoesDeFrota.Remove(movimentacao);
                await _context.SaveChangesAsync();

                resposta.Sucesso = true;
                resposta.Mensagem = "Movimentação deletada com sucesso.";
                return resposta;
            }
            catch (Exception)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro ao deletar movimentação.";
                return resposta;
            }
        }


        public async Task<Resposta<MovimentacaoDeFrota>> BuscarMivimentacaoPorId(int id)
        {
            var resposta = new Resposta<MovimentacaoDeFrota>();
            try
            {
                var movimentacao = await _context.MovimentacoesDeFrota
                    .Include(v=> v.Veiculo)
                    .Include(m=> m.Motorista)
                    .FirstOrDefaultAsync(x => x.Id == id);
                if (movimentacao == null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Movimentação não encontrada.";
                    return resposta;
                }

                resposta.Sucesso = true;    
                resposta.Dados = movimentacao;
                return resposta;


            }
            catch (Exception)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro ao deletar movimentação.";
                return resposta;
            }
        }

       
        public async Task<Resposta<MovimentacaoDeFrota>> EncerrarMovimentacao(int id,EncerrarMovimentacaoDto dto)
        {
            var resposta = new Resposta<MovimentacaoDeFrota>();

            try
            {
                // 🔹 Busca a MOVIMENTAÇÃO, não o veículo
                var movimentacao = await _context.MovimentacoesDeFrota
                    .Include(m => m.Veiculo)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (movimentacao == null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Movimentação não encontrada.";
                    return resposta;
                }

                if (movimentacao.DataHoraRetorno != null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Movimentação já está encerrada.";
                    return resposta;
                }

                // 🔹 Atualiza a movimentação existente
                movimentacao.KmRetorno = dto.KmRetorno;
                movimentacao.DataHoraRetorno = dto.DataHoraRetorno;

                // 🔹 Libera o veículo
                movimentacao.Veiculo.EmRota = false;
                movimentacao.Veiculo.KmAtual = dto.KmRetorno;

                _context.Update(movimentacao);
                await _context.SaveChangesAsync();

                resposta.Sucesso = true;
                resposta.Dados = movimentacao;
                resposta.Mensagem = "Movimentação encerrada com sucesso.";

                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro ao encerrar movimentação: " + ex.Message;
                return resposta;
            }
        }

    }

}

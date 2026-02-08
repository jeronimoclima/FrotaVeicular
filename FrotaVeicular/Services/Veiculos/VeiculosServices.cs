using FrotaVeicular.Data;
using FrotaVeicular.Dtos;
using FrotaVeicular.Models;
using Microsoft.EntityFrameworkCore;

namespace FrotaVeicular.Services.Veiculos
{
    public class VeiculosServices : IVeiculosInterface
    {
        private readonly ConexaoBD _context;

        public VeiculosServices(ConexaoBD context)
        {
            _context = context;
        }
        public async Task<Resposta<Veiculo>> AdicionarVeiculo(AdcionarVeiculoDto Veiculo)
        {
           var resposta = new Resposta<Veiculo>();
            try
            {
                var novoVeiculo = new Veiculo
                {
                    Placa = Veiculo.Placa,
                    CodigoDoVeiculo = Veiculo.CodigoDoVeiculo,
                    Modelo = Veiculo.Modelo,
                    Ano = Veiculo.Ano,
                    KmAtual = Veiculo.KmAtual,
                    EmRota = Veiculo.EmRota
                };
                _context.Veiculos.Add(novoVeiculo);
                await _context.SaveChangesAsync();
                
                resposta.Sucesso = true;
                resposta.Mensagem = "Veículo adicionado com sucesso";
                resposta.Dados = novoVeiculo;
                return resposta;

            }
            catch (Exception)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro ao adicionar veiculo";
                return resposta;
            }
        }

        public async Task<Resposta<Veiculo>> AtualizarVeiculo(Veiculo veiculoAtualizado)
        {
            var resposta = new Resposta<Veiculo>();
            try
            {
                var veiculoExistente = await _context.Veiculos.FindAsync(veiculoAtualizado.Id); 
                if (veiculoExistente == null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Veículo não encontrado";
                    return resposta;
                }
                veiculoExistente.Placa = veiculoAtualizado.Placa;
                veiculoExistente.CodigoDoVeiculo = veiculoAtualizado.CodigoDoVeiculo;
                veiculoExistente.Modelo = veiculoAtualizado.Modelo;
                veiculoExistente.Ano = veiculoAtualizado.Ano;
                veiculoExistente.KmAtual = veiculoAtualizado.KmAtual;
                veiculoExistente.EmRota = veiculoAtualizado.EmRota;

                _context.Veiculos.Update(veiculoExistente);
                await _context.SaveChangesAsync();
                resposta.Sucesso = true;
                resposta.Mensagem = "Veículo atualizado com sucesso";
                resposta.Dados = veiculoExistente;
                return resposta;

            }
            catch (Exception)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro ao atualizar veiculo";
                return resposta;
            }
        }

        public async Task<Resposta<List<Veiculo>>> BuscarTodosOsVeiculos()
        {
            var resposta = new Resposta<List<Veiculo>>();
            try
            {
                var veiculos = await _context.Veiculos.ToListAsync();
                resposta.Sucesso = true;
                resposta.Mensagem = "Veículos localizados com sucesso";
                resposta.Dados = veiculos;
                return resposta;

            }
            catch (Exception)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro ao Localizar veiculo";
                return resposta;
            }
        }

        public async Task<Resposta<Veiculo>> BuscarVeiculoPorCodigo(CodigoVeicularDto codigoDoVeiculo)
        {
            var resposta = new Resposta<Veiculo>();
            try
            {
                var veiculo = await _context.Veiculos
                    .FirstOrDefaultAsync(v => v.CodigoDoVeiculo == codigoDoVeiculo.CodigoDoVeiculo);

                if (veiculo == null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Erro ao Localizar veiculo por codigo";
                    return resposta;
                }

                resposta.Sucesso = true;
                resposta.Mensagem = "Veículo localizado com sucesso";
                resposta.Dados = veiculo;
                return resposta;
            }
            catch (Exception)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro ao Localizar veiculo por codigo";
                return resposta;
            }
        }

        public async  Task<Resposta<Veiculo>> DeletarVeiculo(int id)
        {
            var resposta = new Resposta<Veiculo>();
            try
            {
                var veiculo = await _context.Veiculos.FindAsync(id);
                if (veiculo == null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Veículo não encontrado";
                    return resposta;
                }
                _context.Veiculos.Remove(veiculo);
                await _context.SaveChangesAsync();
                resposta.Sucesso = true;
                resposta.Mensagem = "Veículo excluído com sucesso";
                return resposta;

            }
            catch (Exception)
            {
                resposta.Sucesso = false;
                resposta.Mensagem = "Erro excluir veiculo ";
                return resposta;
            }
        }
    }
}

using FrotaVeicular.Data;
using FrotaVeicular.Dtos;
using FrotaVeicular.Models;
using Microsoft.EntityFrameworkCore;

namespace FrotaVeicular.Services.Motorista
{
    public class MotoristaService : IMotoristaInterface
    {
        private readonly ConexaoBD _context;

        public MotoristaService(ConexaoBD context)
        {
            _context = context;
        }
        public async Task<Resposta<MotoristaModel>> AdicionarMotorita(AdicionarMotoristaDto motorista)
        {
            var resposta = new Resposta<MotoristaModel>();
            try
            {
                var motoristaExistente = await  _context.Motoristas.FirstOrDefaultAsync(m => m.CNH == motorista.CNH);
                if (motoristaExistente != null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Motorista com esta CNH já existe.";
                    resposta.Dados = null;
                    return resposta;
                }

                if (motorista.ValidadeDaCNH.Date < DateTime.Today )
                {
                    resposta.Mensagem = $"Condutor {motorista.Nome} incapacitado de dirigir, CNH vencida!";
                    return resposta;
                }


                var novoMotorista = new MotoristaModel
                {
                    Nome = motorista.Nome,
                    CNH = motorista.CNH,
                    Ativo = motorista.Ativo,
                    ValidadeDaCNH = motorista.ValidadeDaCNH
                };
                await _context.Motoristas.AddAsync(novoMotorista);
                await _context.SaveChangesAsync();
                resposta.Sucesso = true;
                resposta.Mensagem = "Motorista adicionado com sucesso.";
                resposta.Dados = novoMotorista;
                return resposta;

            }
            catch (Exception)
            {
                resposta.Mensagem = "Erro ao adicionar motorista.";
                resposta.Sucesso = false;
                resposta.Dados = null;
                return resposta;
            }
        }



        public async Task<Resposta<MotoristaModel>> AtualizarMotorista(MotoristaModel motorista)
        {
            var resposta = new Resposta<MotoristaModel>();
            try
            {
                var motoristaExistente = await _context.Motoristas.FindAsync(motorista.Id);
                if (motoristaExistente == null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Motorista não encontrado.";
                    resposta.Dados = null;
                    return resposta;
                }
                motoristaExistente.Nome = motorista.Nome;
                motoristaExistente.CNH = motorista.CNH;
                motoristaExistente.Ativo = motorista.Ativo;
                motoristaExistente.ValidadeDaCNH = motorista.ValidadeDaCNH;

                _context.Motoristas.Update(motoristaExistente);
                await _context.SaveChangesAsync();

                resposta.Sucesso = true;
                resposta.Mensagem = "Motorista atualizado com sucesso.";
                resposta.Dados = motoristaExistente;

                return resposta;

            }
            catch (Exception)
            {
                resposta.Mensagem = "Erro ao atualizar motorista.";
                resposta.Sucesso = false;
                resposta.Dados = null;
                return resposta;
            }
        }

        public async Task<Resposta<MotoristaModel>> BuscarMotoristaPorCnh(MotoristaCnhDto cnh)
        {
            var resposta = new Resposta<MotoristaModel>();

            
            try
            {
                var motorista = await _context.Motoristas.FirstOrDefaultAsync(m => m.CNH == cnh.CNH);

                if (motorista != null)
                {
                    resposta.Sucesso = true;
                    resposta.Mensagem = "Motorista encontrado.";
                    resposta.Dados =  motorista;
                    return resposta;
                }
                else
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Motorista não encontrado.";
                    resposta.Dados = null;
                    return resposta;

                }
            }
            catch (Exception)
            {
                resposta.Mensagem = "Erro ao localizar motorista.";
                resposta.Sucesso = false;
                resposta.Dados = null;
                return resposta;
            }
        }

        public async Task<Resposta<List<MotoristaModel>>> BuscarTodosMotoristas()
        {
            var resposta = new Resposta<List<MotoristaModel>>();
            try
            {
                var motoristas = await _context.Motoristas.ToListAsync();
                resposta.Sucesso = true;
                resposta.Mensagem = "Motoristas encontrados.";
                resposta.Dados = motoristas;
                return resposta;

            }
            catch (Exception)
            {
                resposta.Mensagem = "Erro ao localizar motorista.";
                resposta.Sucesso = false;
                resposta.Dados = null;
                return resposta;
            }
        }

        public async  Task<Resposta<MotoristaModel>> DeleteMotorista(int id)
        {
            var resposta = new Resposta<MotoristaModel>();
            try
            {
                var motorista = await _context.Motoristas.FindAsync(id);
                if (motorista == null)
                {
                    resposta.Sucesso = false;
                    resposta.Mensagem = "Motorista não encontrado.";
                    resposta.Dados = null;
                    return resposta;
                }
                _context.Motoristas.Remove(motorista);
                await _context.SaveChangesAsync();
                resposta.Sucesso = true;
                resposta.Mensagem = "Motorista deletado com sucesso.";
                resposta.Dados = motorista;
                return resposta;

            }
            catch (Exception)
            {
                resposta.Mensagem = "Erro ao localizar motorista.";
                resposta.Sucesso = false;
                resposta.Dados = null;
                return resposta;
            }
        }
    }
}

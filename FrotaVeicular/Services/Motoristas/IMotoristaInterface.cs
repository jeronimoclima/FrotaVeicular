using FrotaVeicular.Dtos;
using FrotaVeicular.Models;
using System.Collections.Generic;
using System.Threading.Tasks;



namespace FrotaVeicular.Services.Motorista
{
    public interface IMotoristaInterface
    {
      Task<Resposta<List<MotoristaModel>>> BuscarTodosMotoristas();
        Task<Resposta<MotoristaModel>> BuscarMotoristaPorCnh(MotoristaCnhDto cnh);
        Task<Resposta<MotoristaModel>> AdicionarMotorita(AdicionarMotoristaDto motorista);
        Task<Resposta<MotoristaModel>> AtualizarMotorista(MotoristaModel motorista);
        Task<Resposta<MotoristaModel>> DeleteMotorista(int id);

    }
}

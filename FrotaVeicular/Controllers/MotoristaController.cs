using FrotaVeicular.Dtos;
using FrotaVeicular.Models;
using FrotaVeicular.Services.Motorista;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FrotaVeicular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotoristaController : ControllerBase
    {
        private readonly IMotoristaInterface _motoristaInterface;

        public MotoristaController(IMotoristaInterface motoristaInterface)
        {
            _motoristaInterface = motoristaInterface;
        }
        [HttpPost("AdicionarMotorista")]
        public async Task<IActionResult> AdicionarMotorista([FromBody] AdicionarMotoristaDto adicionarMotoristaDto)
        {
            var motorista = await _motoristaInterface.AdicionarMotorita(adicionarMotoristaDto);
            return Ok(motorista);
        }

        [HttpGet("BuscarTodosMotoristas")]
        public async Task<IActionResult> BuscarTodosMotoristas()
        {
            var motoristas = await _motoristaInterface.BuscarTodosMotoristas();
            return Ok(motoristas);

        }
        [HttpGet("BuscarMotoristaPorCnh")]
        public async Task<IActionResult> BuscarMotoristaPorCnh([FromQuery] MotoristaCnhDto cnhDto)
        {
            var motorista = await _motoristaInterface.BuscarMotoristaPorCnh(cnhDto);
            return Ok(motorista);
        }
        [HttpPut("AtualizarMotorista")]
        public async Task<IActionResult> AtualizarMotorista([FromQuery] MotoristaModel motorista)
        {
            var atualizado = await _motoristaInterface.AtualizarMotorista(motorista);
            return Ok(atualizado);
        }
        [HttpDelete("DeleteMotorista")]
        public async Task<IActionResult> DeleteMotorista( int id)
        {
            var deletado = await _motoristaInterface.DeleteMotorista(id);
            return Ok(deletado);
        }
    }
}

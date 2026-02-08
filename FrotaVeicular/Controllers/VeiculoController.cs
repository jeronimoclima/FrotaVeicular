using FrotaVeicular.Dtos;
using FrotaVeicular.Models;
using FrotaVeicular.Services.Veiculos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FrotaVeicular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VeiculoController : ControllerBase
    {
        private readonly IVeiculosInterface _veiculosInterface;

        public VeiculoController(IVeiculosInterface veiculosInterface)
        {
            _veiculosInterface = veiculosInterface;
        }
        [HttpPost("AdcionarVeiculo")]
        public async Task<IActionResult> AdicionarVeiculo([FromBody] AdcionarVeiculoDto adcionarVeiculoDto)
        {
            var resposta = await _veiculosInterface.AdicionarVeiculo(adcionarVeiculoDto);
            return Ok(resposta);
        }
        [HttpPut("AtualizarVeiculo")]
        public async Task<IActionResult> AtualizarVeiculo([FromBody] Veiculo veiculoAtualizado)
        {
            var resposta = await _veiculosInterface.AtualizarVeiculo(veiculoAtualizado);
            return Ok(resposta);
        }

        [HttpGet("BuscarTodosOsVeiculos")]
        public async Task<IActionResult> BuscarTodosOsVeiculos()
        {
            var resposta = await _veiculosInterface.BuscarTodosOsVeiculos();
            return Ok(resposta);
        }
        [HttpGet("BuscarVeiculoPorCodigo")]
        public async Task<IActionResult> BuscarVeiculoPorCodigo([FromForm] CodigoVeicularDto codigo)
        {
            var resposta = await _veiculosInterface.BuscarVeiculoPorCodigo(codigo);
            return Ok(resposta);

        }

        [HttpDelete("DeletarVeiculo/{id}")]
        public async Task<IActionResult> DeletarVeiculo(int id)
        {
            var resposta = await _veiculosInterface.DeletarVeiculo(id);
            return Ok(resposta);
        }

    }
}

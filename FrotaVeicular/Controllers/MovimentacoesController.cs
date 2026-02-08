using FrotaVeicular.Dtos;
using FrotaVeicular.Services.MovimentacaoDaFrota;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FrotaVeicular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimentacoesController : ControllerBase
    {
        private readonly IMovimentacaoInterface _movimentacaoInterface;

        public MovimentacoesController(IMovimentacaoInterface movimentacaoInterface)
        {
            _movimentacaoInterface = movimentacaoInterface;
        }

        [HttpPost("CadastrarNovaMovimentacaoDeFrota")]
        public async Task<IActionResult> CadastrarNovaMovimentacaoDeFrota([FromBody] RegistroDeMovimentacoesDtos novaMovimentacao)
        {
            var resposta = await _movimentacaoInterface.CadastrarNovaMovimentacaoDeFrota(novaMovimentacao);
            if (resposta.Sucesso)
            {
                return Ok(resposta);
            }
            return BadRequest(resposta);
        }
        [HttpGet("BuscarTodasMovimentacoes")]
        public async Task<IActionResult> BuscarTodasMovimentacoes()
        {
            var resposta = await _movimentacaoInterface.BuscarTodoasAsMivimentacoesDasFrotas();
            if (resposta.Sucesso)
            {
                return Ok(resposta);
            }
            return BadRequest(resposta);
        }
        [HttpPut("AtualizarMovimentacao")]
        public async Task<IActionResult> AtualizarMovimentacao([FromQuery] int idMovimentacao, [FromForm] AtualizarDtos movimentacaoAtualizada)
        {
            var resposta = await _movimentacaoInterface.AtualizarMovimentacaoDeFrota(idMovimentacao, movimentacaoAtualizada);
            if (resposta.Sucesso)
            {
                return Ok(resposta);
            }
            return BadRequest(resposta);
        }

        [HttpDelete("DeletarMovimentacao")]
        public async Task<IActionResult> DeletarMovimentacao([FromQuery] int id)
        {
            var resposta = await _movimentacaoInterface.DeletarMovimentacaoDeFrota(id);
            if (resposta.Sucesso)
            {
                return Ok(resposta);
            }
            return BadRequest(resposta);
        }
        [HttpGet("BuscarMovimentacaoPorId")]
        public async Task<IActionResult> BuscarMovimentacaoPorId([FromQuery] int id)
        {
            var resposta = await _movimentacaoInterface.BuscarMivimentacaoPorId(id);
            if (resposta.Sucesso)
            {
                return Ok(resposta);
            }
            return BadRequest(resposta);
        }
        [HttpGet("BuscarMovimentacaoPorCodigoVeicular")]
        public async Task<IActionResult> BuscarMovimentacaoPorCodigoVeicular([FromQuery] CodigoVeicularDto codigoVeicularDto)
        {
            var resposta = await _movimentacaoInterface.BuscarMovimentacaoPorCodigoVeicular(codigoVeicularDto);
            if (resposta.Sucesso)
            {
                return Ok(resposta);
            }
            return BadRequest(resposta);
        }
        [HttpPut("EncerrarMovimentacao")]
        public async Task<IActionResult> EncerrarMovimentacao( [FromQuery] int id,[FromBody] EncerrarMovimentacaoDto dto)
        {
            var resposta = await _movimentacaoInterface.EncerrarMovimentacao(id, dto);

            if (resposta.Sucesso)
                return Ok(resposta);

            return BadRequest(resposta);
        }

    }
}

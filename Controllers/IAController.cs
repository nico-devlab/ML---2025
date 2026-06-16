using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ML_2025.Models;
using ML_2025.Services;

namespace ML_2025.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IAController : ControllerBase
    {
        private readonly IAService _iaService;
        private readonly Logs _logService;

        public IAController(IAService iaService)
        {
            _iaService = iaService;
            _logService = new Logs();
        }

        [HttpPost("analisar")]
        public async Task<IActionResult> Analisar([FromBody] CodigoRequest req)
        {
            if (req == null || string.IsNullOrEmpty(req.Codigo))
                return BadRequest("Código não fornecido.");

            // Grava o log de requisição de entrada
            _logService.GerarLogRequisicao($"Análise iniciada para a linguagem: {req.Linguagem}");

            var erros = await _iaService.AnalisarCodigoAsync(req.Codigo, req.Linguagem);
            var analiseSalva = await _iaService.SalvarAnaliseAsync(req.Codigo, req.Linguagem, erros);

            // Grava o log completo contendo Entrada -> Saída
            _logService.GerarLogRequisicaoResposta(
                $"Linguagem: {req.Linguagem} | Codigo enviado: {req.Codigo}",
                $"Analise ID {analiseSalva.Id} Finalizada -> Resultado: {analiseSalva.Resultado}"
            );

            return Ok(new { sucesso = true, analiseId = analiseSalva.Id, erros = erros });
        }

        [HttpGet("historico")]
        public async Task<IActionResult> Historico()
        {
            var historico = await _iaService.ObterHistoricoAsync();
            return Ok(historico);
        }

        [HttpPost("feedback")]
        public async Task<IActionResult> Feedback([FromBody] FeedbackRequest req)
        {
            _logService.GerarLogRequisicao($"Feedback acionado para a análise ID: {req.AnaliseId}");
            await _iaService.SalvarFeedbackAsync(req);
            return Ok(new { sucesso = true, mensagem = "Feedback registrado." });
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ML_2025.Data;
using ML_2025.Models;

namespace ML_2025.Services
{
    public class IAService
    {
        private readonly AppDbContext _context;

        public IAService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<string>> AnalisarCodigoAsync(string codigo, string linguaggio)
        {
            List<string> errosEncontrados = new();
            string codigoMinusculo = codigo.ToLower();

            // Busca do banco de dados SQLite TODAS as regras da linguagem selecionada
            var regras = await _context.RegrasSlides
                .Where(r => r.Linguagem.ToLower() == linguaggio.ToLower())
                .ToListAsync();

            // LÓGICA DE IA TOTALMENTE DINÂMICA:
            // Avalia qualquer tipo de erro cadastrado no banco sem usar IFs fixos no C#
            foreach (var regra in regras)
            {
                string erroTermo = regra.PadraoErro.ToLower();
                string corretoTermo = regra.PadraoCorreto.ToLower();

                // Se o código contém o gatilho de erro, mas NÃO possui a correção necessária correspondente:
                if (codigoMinusculo.Contains(erroTermo) && !codigoMinusculo.Contains(corretoTermo))
                {
                    errosEncontrados.Add(regra.Solucao);
                }
            }

            return errosEncontrados;
        }

        public async Task<Analise> SalvarAnaliseAsync(string codigo, string linguagem, List<string> erros)
        {
            string resultadoText = erros.Count == 0 ? "Código válido" : string.Join(" | ", erros);

            var analise = new Analise
            {
                Codigo = codigo,
                Linguagem = linguagem,
                Resultado = resultadoText
            };

            _context.Analises.Add(analise);
            await _context.SaveChangesAsync();
            return analise;
        }

        public async Task<List<Analise>> ObterHistoricoAsync()
        {
            return await _context.Analises
                .OrderByDescending(a => a.Id)
                .Take(10)
                .ToListAsync();
        }

        public async Task SalvarFeedbackAsync(FeedbackRequest request)
        {
            var feedback = new Feedback
            {
                AnaliseId = request.AnaliseId,
                Gostou = request.Gostou
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();
        }
    }
}
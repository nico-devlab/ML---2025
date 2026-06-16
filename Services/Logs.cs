using System;
using System.IO;

namespace ML_2025.Services
{
    public class Logs
    {
        private void GarantirDiretorio(string caminho)
        {
            string pasta = Path.GetDirectoryName(caminho);
            if (!Directory.Exists(pasta)) Directory.CreateDirectory(pasta);
        }

        public void GerarLogRequisicao(string input)
        {
            string log = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss.fff") + " - " + input;
            string caminho = @"Logs\LogRequisicao.txt";
            
            GarantirDiretorio(caminho);
            File.AppendAllText(caminho, log + "\n");
        }

        public void GerarLogRequisicaoResposta(string input, string resposta)
        {
            string log = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss.fff") + " - " + input + " - " + resposta;
            string caminho = @"Logs\LogRequisicaoResposta.txt";
            
            GarantirDiretorio(caminho);
            File.AppendAllText(caminho, log + "\n");
        }
    }
}
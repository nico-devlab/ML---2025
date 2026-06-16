using System.ComponentModel.DataAnnotations;

namespace ML_2025.Models
{
    public class RegraSistema
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Linguagem { get; set; } = string.Empty;

        [Required]
        public string PadraoErro { get; set; } = string.Empty;

        [Required]
        public string PadraoCorreto { get; set; } = string.Empty;

        [Required]
        public string Solucao { get; set; } = string.Empty;
    }
}
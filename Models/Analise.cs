using System;
using System.ComponentModel.DataAnnotations;

namespace ML_2025.Models
{
    public class Analise
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        public string Linguagem { get; set; } = string.Empty;

        [Required]
        public string Resultado { get; set; } = string.Empty;

        public string DataAnalise { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }
}
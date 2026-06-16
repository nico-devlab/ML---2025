using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ML_2025.Models
{
    public class Feedback
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AnaliseId { get; set; }

        [Required]
        public bool Gostou { get; set; }

        public string DataFeedback { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }
}
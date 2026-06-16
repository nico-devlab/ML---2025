namespace ML_2025.Models
{
    public class CodigoRequest
    {
        public string Codigo { get; set; } = string.Empty;
        public string Linguagem { get; set; } = string.Empty;
    }

    public class FeedbackRequest
    {
        public int AnaliseId { get; set; }
        public bool Gostou { get; set; }
    }
}
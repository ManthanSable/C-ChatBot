namespace Chatbot.Api.Models
{
    public class NlpResult
    {
        public string Intent { get; set; }
        public string Reply { get; set; }
        public double Confidence { get; set; }
    }
}

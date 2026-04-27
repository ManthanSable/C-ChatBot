namespace Chatbot.Data.Models
{
    public class ChatLog
    {
        public int Id { get; set; }
        public string SessionId { get; set; }
        public string UserMessage { get; set; }
        public string BotMessage { get; set; }
        public string Intent { get; set; }
        public double Confidence { get; set; }
        public DateTime Timestamp { get; set; }
    }
}

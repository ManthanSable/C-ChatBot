using Chatbot.Data;
using Chatbot.Data.Models;

namespace Chatbot.Api.Services
{
    public class ChatLogService
    {
        private readonly AppDbContext _context;

        public ChatLogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveLogAsync(string sessionId, string userMsg, string botMsg, string intent, double confidence)
        {
            var log = new ChatLog
            {
                SessionId = sessionId,
                UserMessage = userMsg,
                BotMessage = botMsg,
                Intent = intent,
                Confidence = confidence,
                Timestamp = DateTime.Now
            };

            _context.ChatLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}

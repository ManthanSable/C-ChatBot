using Microsoft.AspNetCore.Mvc;
using Chatbot.Api.Models;
using Chatbot.Api.Services;

namespace Chatbot.Api.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly NlpService _nlp;
        private readonly FaqService _faq;
        private readonly ChatLogService _logs;

        public ChatController(NlpService nlp, FaqService faq, ChatLogService logs)
        {
            _nlp = nlp;
            _faq = faq;
            _logs = logs;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Message cannot be empty.");

            var nlp = await _nlp.ProcessAsync(request.Message);
            string finalReply = nlp.Reply;

            var faq = await _faq.SearchFaqAsync(request.Message);
            if (faq != null)
            {
                finalReply = faq.Answer;
            }

            await _logs.SaveLogAsync(
                request.SessionId,
                request.Message,
                finalReply,
                nlp.Intent,
                nlp.Confidence
            );

            return Ok(new { reply = finalReply });
        }
    }
}
